using Amazon.Lambda.Core;
using Amazon.Lambda.Annotations;
using Amazon.Lambda.Annotations.APIGateway;
using System.Net;
using Storage.Lambda.Services;
using Storage.Lambda.Helpers;
using Storage.Lambda.Responses;
using Storage.Lambda.Requests;

[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

namespace Storage.Lambda;

/// <summary>
/// A collection of sample Lambda functions that provide a REST api for doing simple math calculations. 
/// </summary>
public class Functions(
    PresignedUrlService urlService,
    ObjectsService objectsService)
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

    [LambdaFunction]
    [HttpApi(LambdaHttpMethod.Post, "/{bucket}/delete")]
    public async Task<IHttpResult> DeleteObjectsAsync(
        string bucket,
        [FromBody] DeleteObjectsRequest request,
        ILambdaContext context)
    {
        try
        {
            var cancellationToken = CancellationTokenHelper.Create(context.RemainingTime);
            var erroredKeys = await objectsService.DeleteObjectsAsync(bucket, request.Keys, cancellationToken);

            DeleteObjectsResponse response = new(erroredKeys);

            return HttpResults.Ok(response);
        }
        catch (OperationCanceledException)
        {
            context.Logger.LogInformation("Request '{requestId}' gateway timed out.", context.AwsRequestId);
            return HttpResults.NewResult(HttpStatusCode.GatewayTimeout);
        }
        catch (Exception ex)
        {
            context.Logger.LogError(
                "Request '{requestId}' failed: {ex}",
                context.AwsRequestId,
                ex);

            return HttpResults.InternalServerError("Failed to delete objects.");
        }
    }
}
