using Users.Application.Models.Storage;

namespace Users.Application.Abstractions;

public interface IStorageClient
{
    Task<FetchStorageUrlResponse> GetPresignedUrl(string key, CancellationToken cancellationToken);

    Task<UploadStorageUrlResponse> UploadAsync(string type, CancellationToken cancellationToken);

    Task<DeleteObjectsResponse> DeleteAsync(List<string> keys, CancellationToken cancellationToken);
}
