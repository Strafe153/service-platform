using Amazon.Lambda.Core;
using Amazon.Lambda.Annotations;
using Amazon.Lambda.Annotations.APIGateway;

[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

namespace Storage.Lambda;

/// <summary>
/// A collection of sample Lambda functions that provide a REST api for doing simple math calculations. 
/// </summary>
public class Functions(PresignedUrlService urlService)
{
    [LambdaFunction]
    [HttpApi(LambdaHttpMethod.Get, "/upload/{bucket}")]
    public async Task<IHttpResult> CreateUploadUrl(string bucket, [FromQuery] string type)
    {
        try
        {
            var key = $"{Guid.CreateVersion7():N}";
            var url = await urlService.GetPresignedUploadUrl(bucket, key, type);

            CreateUploadUrlResponse response = new(key, url);

            return HttpResults.Ok(response);
        }
        catch
        {
            return HttpResults.InternalServerError("Failed to create a presigned URL for image uploading.");
        }
    }

    [LambdaFunction]
    [HttpApi(LambdaHttpMethod.Get, "/{bucket}/{key}")]
    public async Task<IHttpResult> CreateFetchUrl(string bucket, string key)
    {
        try
        {
            var url = await urlService.GetPresignedFetchUrl(bucket, key);
            return HttpResults.Ok(url);
        }
        catch
        {
            return HttpResults.InternalServerError("Failed to create a presigned URL for image fetching.");
        }
    }
}

public record CreateUploadUrlResponse(string Key, string Url);