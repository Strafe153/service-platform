using System.Text.Json;
using Amazon.Lambda;
using Amazon.Lambda.Model;
using Amazon.Runtime;
using Amazon.SecretsManager;
using Amazon.SecretsManager.Model;
using Keycloak.AuthServices.Authorization;
using Users.Api.Configurations;
using Users.Api.Configurations.Authorization;
using Users.Api.Configurations.Messaging;
using Users.Infrastructure.Storage;

namespace Integration.Tests;

public class FlociSeeder(FlociSeederOptions configOptions)
{
    private const string CreateUploadUrlFunction = "CreateUploadUrl";
    private const string CreateFetchUrlFunction = "CreateFetchUrl";

    public Task SeedAsync()
    {
        System.Environment.SetEnvironmentVariable(Constants.AwsAccessKeyName, Constants.AwsAccessKey);
        System.Environment.SetEnvironmentVariable(Constants.AwsSecretKeyName, Constants.AwsSecretkey);

        BasicAWSCredentials awsCredentials = new(Constants.AwsAccessKey, Constants.AwsSecretkey);

        var flociUrl = $"http://localhost:{configOptions.FlociPort}";

        AmazonSecretsManagerConfig secretsConfig = new()
        {
            ServiceURL = flociUrl,
            AuthenticationRegion = Constants.AwsRegion,
            UseHttp = true,
        };

        using AmazonSecretsManagerClient client = new(awsCredentials, secretsConfig);

        return Task.WhenAll(
            SeedDatabaseConfigAsync(client),
            SeedRabbitMqConfigAsync(client),
            SeedStorageConfigAsync(client),
            SeedKeycloakConfigAsync(client),
            SeedKeycloakAdminConfigAsync(client),
            SeedOpenTelemetryConfigAsync(client));
    }

    public Task DeployLambdaAsync(string storageUrl)
    {
        var uploadUrlTask = RegisterLambda(
            storageUrl,
            CreateUploadUrlFunction,
            $"Storage.Lambda::Storage.Lambda.Functions_CreateUploadUrl_Generated::{CreateUploadUrlFunction}");

        var fetchUrlTask = RegisterLambda(
            storageUrl,
            CreateFetchUrlFunction,
            $"Storage.Lambda::Storage.Lambda.Functions_CreateFetchUrl_Generated::{CreateFetchUrlFunction}");

        return Task.WhenAll(uploadUrlTask, fetchUrlTask);
    }

    public Task DeleteLambdaAsync()
    {
        DeleteFunctionRequest uploadRequest = new()
        {
            FunctionName = CreateUploadUrlFunction
        };

        DeleteFunctionRequest fetchRequest = new()
        {
            FunctionName = CreateFetchUrlFunction
        };

        using var lambdaClient = CreateLambdaClient();

        var uploadTask = lambdaClient.DeleteFunctionAsync(uploadRequest);
        var fetchTask = lambdaClient.DeleteFunctionAsync(fetchRequest);

        return Task.WhenAll(uploadTask, fetchTask);
    }

    private Task<CreateSecretResponse> SeedDatabaseConfigAsync(AmazonSecretsManagerClient client)
    {
        CreateSecretRequest request = new()
        {
            Name = ConfigConstants.Database,
            SecretString = configOptions.DbConnectionString,
        };

        return client.CreateSecretAsync(request);
    }

    private Task<CreateSecretResponse> SeedRabbitMqConfigAsync(AmazonSecretsManagerClient client)
    {
        RabbitMqOptions options = new()
        {
            Host = "localhost",
            Username = Constants.RabbitMqUser,
            Password = Constants.RabbitMqPassword,
            Port = configOptions.RabbitMqPort,
        };

        CreateSecretRequest request = new()
        {
            Name = ConfigConstants.RabbitMq,
            SecretString = JsonSerializer.Serialize(options),
        };

        return client.CreateSecretAsync(request);
    }

    private Task<CreateSecretResponse> SeedStorageConfigAsync(AmazonSecretsManagerClient client)
    {
        var url = $"http://localhost:{configOptions.StoragePort}";

        StorageOptions options = new()
        {
            Url = url,
            Bucket = "users",
        };

        CreateSecretRequest request = new()
        {
            Name = ConfigConstants.Storage,
            SecretString = JsonSerializer.Serialize(options),
        };

        return client.CreateSecretAsync(request);
    }

    private Task<CreateSecretResponse> SeedKeycloakConfigAsync(AmazonSecretsManagerClient client)
    {
        var url = $"http://localhost:{configOptions.KeycloakPort}/";

        KeycloakOptions options = new()
        {
            Realm = "users",
            AuthServerUrl = url,
            SslRequired = "none",
            Resource = "user",
            VerifyTokenAudience = true,
            Credentials = new()
            {
                Secret = "vGFERwcZYrCJdnWebH9JB9EaSr8AQf8C",
            },
            EnableRolesMapping = RolesClaimTransformationSource.ResourceAccess,
            RoleClaimType = "resource_access.user.roles",
        };

        CreateSecretRequest request = new()
        {
            Name = ConfigConstants.Keycloak,
            SecretString = JsonSerializer.Serialize(options),
        };

        return client.CreateSecretAsync(request);
    }

    private Task<CreateSecretResponse> SeedKeycloakAdminConfigAsync(AmazonSecretsManagerClient client)
    {
        var url = $"http://localhost:{configOptions.KeycloakPort}/";

        KeycloakAdminOptions options = new()
        {
            Realm = "users",
            AuthServerUrl = url,
            SslRequired = "none",
            Resource = "admin-api",
            VerifyTokenAudience = true,
            Credentials = new()
            {
                Secret = "R1SzmswuIeEX5sKFvcvbnUUzQUlAKIdX",
            },
        };

        CreateSecretRequest request = new()
        {
            Name = ConfigConstants.KeycloakAdmin,
            SecretString = JsonSerializer.Serialize(options),
        };

        return client.CreateSecretAsync(request);
    }

    private static Task<CreateSecretResponse> SeedOpenTelemetryConfigAsync(AmazonSecretsManagerClient client)
    {
        CreateSecretRequest request = new()
        {
            Name = ConfigConstants.OpenTelemetry,
            // Port that is occupied by nothing, since I don't really need telemetry for my tests
            SecretString = "http://localhost:1",
        };

        return client.CreateSecretAsync(request);
    }

    private async Task RegisterLambda(string storageUrl, string name, string handler)
    {
        var functionPath = Path.Combine(
            AppContext.BaseDirectory,
            "..",
            "..",
            "..",
            "..",
            "..",
            "..",
            "storage",
            "Storage.Lambda",
            "bin",
            "Release",
            "function.zip");

        var file = await File.ReadAllBytesAsync(functionPath);

        CreateFunctionRequest request = new()
        {
            FunctionName = name,
            Runtime = new Runtime("dotnet10"),
            Handler = handler,
            Role = "arn:aws:iam::000000000000:role/test",
            Timeout = 30,
            Code = new FunctionCode
            {
                ZipFile = new MemoryStream(file),
            },
            Environment = new Amazon.Lambda.Model.Environment
            {
                Variables = new()
                {
                    [Constants.StorageUrlName] = storageUrl,
                },
            },
        };

        using var lambdaClient = CreateLambdaClient();
        await lambdaClient.CreateFunctionAsync(request);
    }

    private AmazonLambdaClient CreateLambdaClient()
    {
        BasicAWSCredentials credentials = new(Constants.AwsAccessKey, Constants.AwsSecretkey);

        AmazonLambdaConfig config = new()
        {
            ServiceURL = $"http://localhost:{configOptions.FlociPort}",
            AuthenticationRegion = Constants.AwsRegion,
        };

        AmazonLambdaClient client = new(credentials, config);
        
        return client;
    }
}
