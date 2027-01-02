using Users.Api.Services;
using Users.Application.Abstractions;
using Users.Infrastructure.Storage;

namespace Users.Api.Configurations;

public static class StorageConfig
{
    public static async Task ConfigureStorageAsync(
        this IServiceCollection services,
        SecretsManagerService secretsService)
    {
        var storageOptions = await secretsService.GetConfigAsync<StorageOptions>(ConfigConstants.Storage);

        services.Configure<StorageOptions>(o =>
        {
            o.Url = storageOptions.Url;
            o.Bucket = storageOptions.Bucket;
        });

        services.AddSingleton<IStorageClient, StorageClient>();
    }
}
