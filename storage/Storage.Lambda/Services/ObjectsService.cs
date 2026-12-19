using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.Extensions.DependencyInjection;
using Storage.Lambda.Configurations;

namespace Storage.Lambda.Services;

public class ObjectsService([FromKeyedServices(StorageConfiguration.Internal)] IAmazonS3 s3)
{
    public async Task<List<string>> DeleteObjectsAsync(
        string bucket,
        List<string> keys,
        CancellationToken cancellationToken)
    {
        if (keys.Count == 0)
        {
            return [];
        }

        var keyVersions = keys.Select(k => new KeyVersion { Key = k }).ToList();

        DeleteObjectsRequest request = new()
        {
            BucketName = bucket,
            Objects = keyVersions,
        };

        try
        {
            var response = await s3.DeleteObjectsAsync(request, cancellationToken);
            return GetErroredKeys(response);
        }
        catch (DeleteObjectsException ex)
        {
            return GetErroredKeys(ex.Response);
        }
    }

    private static List<string> GetErroredKeys(DeleteObjectsResponse response) =>
        response.DeleteErrors?.Select(o => o.Key).ToList() ?? [];
}
