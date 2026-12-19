using System.Net;
using System.Text.Json;
using Amazon.Lambda;
using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.Model;
using Microsoft.Extensions.Options;
using Users.Application.Abstractions;
using Users.Application.Models.Storage;

namespace Users.Infrastructure.Storage;

public sealed class StorageClient : IStorageClient
{
    private const string RequestVersion = "2.0";

    private readonly IAmazonLambda _lambda;
    private readonly StorageConfiguration _configuration;

    public StorageClient(IAmazonLambda lambda, IOptions<StorageConfiguration> configuration)
    {
        _lambda = lambda;
        _configuration = configuration.Value;
    }

    public async Task<FetchStorageUrlResponse> GetPresignedUrl(string key, CancellationToken cancellationToken)
    {
        var bucket = _configuration.Bucket;
        var path = $"/{bucket}/{key}";

        APIGatewayHttpApiV2ProxyRequest proxyRequest = new()
        {
            Version = RequestVersion,
            RouteKey = "GET /{bucket}/{key}",
            RawPath = path,
            PathParameters = new Dictionary<string, string>
            {
                ["bucket"] = bucket,
                ["key"] = key,
            },
            RequestContext = new()
            {
                Http = new()
                {
                    Method = "GET",
                    Path = path,
                },
            },
        };

        var invokeRequest = CreateInvokeRequest("CreateFetchUrl", proxyRequest);
        var response = await InvokeAsync(invokeRequest, cancellationToken);

        return new(response.Body);
    }

    public async Task<UploadStorageUrlResponse> UploadAsync(string type, CancellationToken cancellationToken)
    {
        var bucket = _configuration.Bucket;
        var path = $"/upoad/{bucket}";
        
        APIGatewayHttpApiV2ProxyRequest proxyRequest = new()
        {
            Version = RequestVersion,
            RouteKey = "GET /upload/{bucket}",
            RawPath = path,
            RawQueryString = $"type={type}",
            PathParameters = new Dictionary<string, string>
            {
                ["bucket"] = bucket,
            },
            QueryStringParameters = new Dictionary<string, string>
            {
                ["type"] = type,
            },
            RequestContext = new()
            {
                Http = new()
                {
                    Method = "GET",
                    Path = path,
                },
            },
        };

        var invokeRequest = CreateInvokeRequest("CreateUploadUrl", proxyRequest);
        var response = await InvokeAsync(invokeRequest, cancellationToken);

        var urlResponse = JsonSerializer.Deserialize<UploadStorageUrlResponse>(response.Body)
            ?? throw new InvalidOperationException("Failed to deserialize upload storage URL response");

        return urlResponse;
    }

    public async Task<DeleteObjectsResponse> DeleteAsync(List<string> keys, CancellationToken cancellationToken)
    {
        var bucket = _configuration.Bucket;
        var path = $"/{bucket}/delete";

        var body = JsonSerializer.Serialize(new { Keys = keys });

        APIGatewayHttpApiV2ProxyRequest proxyRequest = new()
        {
            Version = RequestVersion,
            RouteKey = "POST /{bucket}/delete",
            RawPath = path,
            PathParameters = new Dictionary<string, string>
            {
                ["bucket"] = bucket,
            },
            Body = body,
            RequestContext = new()
            {
                Http = new()
                {
                    Method = "POST",
                    Path = path,
                },
            },
        };

        var invokeRequest = CreateInvokeRequest("DeleteObjects", proxyRequest);
        var response = await InvokeAsync(invokeRequest, cancellationToken);

        var deleteResponse = JsonSerializer.Deserialize<DeleteObjectsResponse>(response.Body)
            ?? throw new InvalidOperationException("Failed to deserialize upload storage URL response");

        return deleteResponse;
    }

    private static InvokeRequest CreateInvokeRequest(
        string functionName,
        APIGatewayHttpApiV2ProxyRequest request)
    {
        var payload = JsonSerializer.Serialize(request);

        InvokeRequest invokeRequest = new()
        {
            FunctionName = functionName,
            InvocationType = InvocationType.RequestResponse,
            Payload = payload,
        };

        return invokeRequest;
    }

    private async Task<APIGatewayHttpApiV2ProxyResponse> InvokeAsync(
        InvokeRequest request,
        CancellationToken cancellationToken)
    {
        const string unsuccessfulResponseMessage = "The response was not successful";

        var response = await _lambda.InvokeAsync(request, cancellationToken);

        if (!string.IsNullOrEmpty(response.FunctionError))
        {
            throw new InvalidOperationException(unsuccessfulResponseMessage);
        }

        var proxyResponse = await JsonSerializer.DeserializeAsync<APIGatewayHttpApiV2ProxyResponse>(
            response.Payload, cancellationToken: cancellationToken)
                ?? throw new InvalidOperationException("Failed to deserialize the response");

        if (proxyResponse.StatusCode != (int)HttpStatusCode.OK)
        {
            throw new InvalidOperationException(unsuccessfulResponseMessage);
        }

        return proxyResponse;
    }
}
