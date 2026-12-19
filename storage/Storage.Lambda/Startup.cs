using Amazon.S3;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Storage.Lambda.Configurations;
using Storage.Lambda.Services;

namespace Storage.Lambda;

[Amazon.Lambda.Annotations.LambdaStartup]
public class Startup
{
    public void ConfigureServices(IServiceCollection services)
    {
        var builder = new ConfigurationBuilder().AddJsonFile("appsettings.json");
        var configuration = builder.Build();

        services.AddSingleton<IConfiguration>(configuration);

        services.Configure<StorageConfiguration>(configuration.GetSection("Storage"));
        services.Configure<PresignedUrlConfiguration>(configuration.GetSection("PresignedUrl"));

        services.AddSingleton<PresignedUrlService>();
        services.AddSingleton<ObjectsService>();

        RegisterS3(services, StorageConfiguration.Public, options => options.PublicUrl);
        RegisterS3(services, StorageConfiguration.Internal, options => options.InternalUrl);

        //// Add AWS Systems Manager as a potential provider for the configuration. This is 
        //// available with the Amazon.Extensions.Configuration.SystemsManager NuGet package.
        //builder.AddSystemsManager("/app/settings");

        //// Example of using the AWSSDK.Extensions.NETCore.Setup NuGet package to add
        //// the Amazon S3 service client to the dependency injection container.
        // services.AddAWSService<Amazon.S3.IAmazonS3>();
    }

    private static void RegisterS3(
        IServiceCollection services,
        string key,
        Func<StorageConfiguration, string> urlFunc)
    {
        services.AddKeyedSingleton<IAmazonS3>(key, (provider, _) =>
        {
            var options = provider.GetRequiredService<IOptions<StorageConfiguration>>().Value;

            AmazonS3Config config = new()
            {
                ServiceURL = urlFunc(options),
                AuthenticationRegion = options.Region,
                ForcePathStyle = true,
            };

            return new AmazonS3Client(config);
        });
    }
}
