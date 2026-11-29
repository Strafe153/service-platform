using Users.Application.Models;

namespace Users.Application.Abstractions;

public interface IStorageClient
{
    Task<FetchStorageUrlResponse> GetPresignedUrl(string key, CancellationToken cancellationToken);

    Task<UploadStorageUrlResponse> UploadAsync(string type, CancellationToken cancellationToken);
}