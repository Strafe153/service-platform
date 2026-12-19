using Users.Application.Abstractions;
using Users.Domain.Aggregates.DeleteProfilePictureMessage;

namespace Users.Api.BackgroundServices;

public class DeleteProfilePictureBackgroundService(
    IServiceScopeFactory scopeFactory,
    IStorageClient storageClient,
    ILogger<DeleteProfilePictureBackgroundService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var repository = scope.ServiceProvider.GetRequiredService<IDeleteProfilePictureMessageRepository>();

            var delayTask = Task.Delay(TimeSpan.FromSeconds(60), stoppingToken);

            try
            {
                var keys = await repository.GetKeysAsync(stoppingToken);
                
                if (keys.Count > 0)
                {
                    var erroredKeysResponse = await storageClient.DeleteAsync(keys, stoppingToken);
                    await repository.RemoveAsync(erroredKeysResponse.ErroredKeys);
                }
            }
            catch (Exception ex)
            {
                logger.LogError("Failed to delete stale profile pictures: {ex}", ex);
            }

            await delayTask;
        }
    }
}
