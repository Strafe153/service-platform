using System.Net;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Configurations;
using DotNet.Testcontainers.Containers;
using DotNet.Testcontainers.Images;
using DotNet.Testcontainers.Networks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Testcontainers.Floci;
using Testcontainers.Keycloak;
using Testcontainers.PostgreSql;
using Testcontainers.RabbitMq;
using Users.Infrastructure;
using Xunit;

namespace Integration.Tests;

public class UsersWebApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private const int InternalKeycloakPort = 8080;
    private const int InternalFlociPort = 4566;
    private const int InternalStoragePort = 5147;

    private const string FlociName = "floci-integration";
    
    private static readonly string _socket = Environment.GetEnvironmentVariable("PODMAN_SOCKET")
        ?? "/run/user/1000/podman/podman.sock";

    // should be moved into floci as well, when lambdas are fixed
    private static readonly PostgreSqlContainer _postgresContainer =
        new PostgreSqlBuilder("docker.io/postgres:16").Build();

    private static readonly RabbitMqContainer _rabbitMqcontainer = new RabbitMqBuilder(
        "docker.io/library/rabbitmq:4.2.0-management")
            .WithUsername(Constants.RabbitMqUser)
            .WithPassword(Constants.RabbitMqPassword)
            .Build();

    private readonly KeycloakContainer _keycloakContainer = new KeycloakBuilder("quay.io/keycloak/keycloak:26.4")
        .WithEnvironment("KEYCLOAK_ADMIN", "admin")
        .WithEnvironment("KEYCLOAK_ADMIN_PASSWORD", "qwerty")
        .WithResourceMapping(GetRootFilePath("users-realm.json"), "/opt/keycloak/data/import")
        .WithCommand("--import-realm")
        .WithWaitStrategy(Wait.ForUnixContainer().UntilHttpRequestIsSucceeded(request =>
            request
                .ForPort(InternalKeycloakPort)
                .ForPath("/realms/users/.well-known/openid-configuration")
                .ForStatusCode(HttpStatusCode.OK)))
        .Build();

    private static readonly INetwork _network = new NetworkBuilder().Build();

    private static readonly FlociContainer _flociContainer = new FlociBuilder("docker.io/floci/floci:2.6.0")
        .WithNetwork(_network)
        .WithName(FlociName)
        .WithPortBinding(InternalFlociPort, true)
        .WithBindMount(_socket, "/var/run/docker.sock", AccessMode.ReadWrite)
        .WithCreateParameterModifier(p =>
        {
            // In rootless Podman maps to current user
            p.User = "root";
            // Disable SELinux for the contianer
            p.HostConfig?.SecurityOpt = ["label=disable"];
        })
        .Build();

    private static readonly IFutureDockerImage _storageImage = new ImageFromDockerfileBuilder()
        .WithDockerfileDirectory(
            Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "..", "storage", "Storage.Lambda"))
        .WithDockerfile("Dockerfile")
        .Build();

    private static IContainer _storageContainer = default!;

    private FlociSeeder _flociSeeder = default!;

    public static Guid AdminId => Guid.Parse("01b940e9-4cb8-4035-97d8-59ceb16a4338");
    public static Guid TestId => Guid.Parse("7e5054cb-1609-4979-a40d-c0db5cffa938");
    public static Guid JokerId => Guid.Parse("d2399895-cdfb-4329-a487-9d94ab31fbe2");
    public static Guid CrowId => Guid.Parse("2e26ecc2-3476-49e1-bab5-4f97d031a2c3");
    public static Guid FoxId => Guid.Parse("df07d570-eb42-457e-89fd-51781ab7db94");
    public static Guid SkullId => Guid.Parse("10a43689-df86-4aae-8c0e-4ea4223acd66");

    public string KeycloakTokenUrl
    {
        get
        {
            var port = _keycloakContainer.GetMappedPublicPort(InternalKeycloakPort);
            return $"http://localhost:{port}/realms/users/protocol/openid-connect/token";
        }
    }

    public string StorageUrl { get; } =  $"http://{FlociName}:{InternalFlociPort}";

    public async ValueTask InitializeAsync()
    {
        await _network.CreateAsync();

        await Task.WhenAll(
            _postgresContainer.StartAsync(),
            _rabbitMqcontainer.StartAsync(),
            _keycloakContainer.StartAsync(),
            _flociContainer.StartAsync(),
            _storageImage.CreateAsync());

        _storageContainer = new ContainerBuilder(_storageImage)
            .WithNetwork(_network)
            .WithEnvironment("ASPNETCORE_ENVIRONMENT", "Development")
            .WithEnvironment("ASPNETCORE_HTTP_PORTS", InternalStoragePort.ToString())
            .WithEnvironment(Constants.StorageUrlName, StorageUrl)
            .WithEnvironment(Constants.AwsAccessKeyName, Constants.AwsAccessKey)
            .WithEnvironment(Constants.AwsSecretKeyName, Constants.AwsSecretkey)
            .WithEnvironment(Constants.AwsRegionName, Constants.AwsRegion)
            .WithPortBinding(InternalStoragePort, true)
            .Build();

        await _storageContainer.StartAsync();

        await SeedFlociAsync();
        await SeedDataAsync();
    }

    public override async ValueTask DisposeAsync()
    {
        await _flociSeeder.DeleteLambdaAsync();

        await _storageContainer.StopAsync();
        await _flociContainer.StopAsync();

        await Task.WhenAll(
            _postgresContainer.StopAsync(),
            _rabbitMqcontainer.StopAsync(),
            _keycloakContainer.StopAsync());

        await _storageImage.DeleteAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        var flociPort = _flociContainer.GetMappedPublicPort(InternalFlociPort);

        builder.UseSetting("AWS:ServiceURL", $"http://localhost:{flociPort}");
        builder.UseSetting("AWS:AuthenticationRegion", Constants.AwsRegion);
        builder.UseSetting("AWS:UseHttp", "true");

        builder.ConfigureTestServices(options =>
        {
            var connectionString = _postgresContainer.GetConnectionString();

            options
                .RemoveAll(typeof(DbContextOptions<DatabaseContext>))
                .AddDbContext<DatabaseContext>(b => b.UseNpgsql(connectionString));
        });
    }

    private async Task SeedFlociAsync()
    {
        FlociSeederOptions configOptions = new()
        {
            DbConnectionString = _postgresContainer.GetConnectionString(),
            FlociPort = _flociContainer.GetMappedPublicPort(InternalFlociPort),
            RabbitMqPort = _rabbitMqcontainer.GetMappedPublicPort(),
            StoragePort = _storageContainer.GetMappedPublicPort(InternalStoragePort),
            KeycloakPort = _keycloakContainer.GetMappedPublicPort(InternalKeycloakPort),
        };

        _flociSeeder = new(configOptions);

        await _flociSeeder.SeedAsync();
        await _flociSeeder.DeployLambdaAsync(StorageUrl);
    }

    private async Task SeedDataAsync()
    {
        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DatabaseContext>();

        await context.Database.MigrateAsync();

        await using var transaction = await context.Database.BeginTransactionAsync();

#pragma warning disable EF1002
        await context.Database.ExecuteSqlRawAsync($"""
            INSERT INTO public."Users"
            (
                "Id",
                "Email",
                "FirstName",
                "LastName",
                "PhoneNumber",
                "BirthDate",
                "AuthProviderId"
            )
            VALUES
            (
                '{AdminId}',
                'admin@mail.com',
                'Admin',
                'Admin',
                '0953189734',
                '1989-10-11',
                'f998a5c2-9173-4587-8724-c609750fe8b9'
            ),
            (
                '{TestId}',
                'test@mail.com',
                'Test',
                'User',
                '0987023981',
                '1997-08-24',
                'b3cb8ebf-9c74-416a-a888-b128cdb218e5'
            ),
            (
                '{JokerId}',
                'joker@mail.com',
                'Ren',
                'Amamiya',
                '0987654321',
                '2000-02-19',
                '20fb8609-cc35-406e-ada6-92f3cef5abec'
            ),
            (
                '{CrowId}',
                'crow@pubsec.com',
                'Goro',
                'Akechi',
                '0668972341',
                '1999-05-07',
                '5d749445-df56-4ec1-b70a-2c332fc5b31d'
            ),
            (
                '{FoxId}',
                'fox@phantoms.com',
                'Yusuke',
                'Kitagawa',
                '0991098277',
                '2000-09-29',
                '2e34290a-4c44-4f8c-add4-7839f36559ee'
            ),
            (
                '{SkullId}',
                'skull@phantoms.com',
                'Ryuji',
                'Sakamoto',
                '0959348791',
                '2000-06-13',
                '8adad3e2-2613-4923-80c4-5d1e9d80b39a'
            );

            INSERT INTO public."Addresses"
            (
                "UserId",
                "Country",
                "State",
                "City",
                "ZipCode"
            )
            VALUES
            (
                '{AdminId}',
                'Ukraine',
                'Kyiv Oblast',
                'Kyiv',
                '01001'
            ),
            (
                '{TestId}',
                'USA',
                'California',
                'Torrance',
                '90501'
            ),
            (
                '{JokerId}',
                'Japan',
                'Tokyo',
                'Yongenjaya',
                '100-1234'
            ),
            (
                '{CrowId}',
                'Japan',
                'Tokyo',
                'Shinjuku',
                '101-8656'
            ),
            (
                '{FoxId}',
                'Japan',
                'Tokyo',
                'Jinbocho',
                '101-0051'
            ),
            (
                '{SkullId}',
                'Japan',
                'Tokyo',
                'Kichijoji',
                '180-0002'
            )
        """);
#pragma warning restore EF1002

        await transaction.CommitAsync();
        await context.SaveChangesAsync();
    }

    private static string GetRootFilePath(string fileName) =>
        Path.Combine(
            AppContext.BaseDirectory,
            "..",
            "..",
            "..",
            fileName);
}
