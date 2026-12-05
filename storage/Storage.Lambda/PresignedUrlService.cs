using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.Extensions.Options;

namespace Storage.Lambda;

public sealed class PresignedUrlService
{
    private readonly IAmazonS3 _s3;
    private readonly PresignedUrlConfiguration _config;

    public PresignedUrlService(IAmazonS3 s3, IOptions<PresignedUrlConfiguration> options)
    {
        _s3 = s3;
        _config = options.Value;
    }

    public Task<string> GetPresignedUploadUrl(string bucket, string key, string contentType)
    {
        var request = CreateBaseRequest();
        
        request.Verb = HttpVerb.PUT;
        request.BucketName = bucket;
        request.Key = key;
        request.ContentType = contentType;

        return _s3.GetPreSignedURLAsync(request);
    }

    public Task<string> GetPresignedFetchUrl(string bucket, string key)
    {
        var request = CreateBaseRequest();
        
        request.Verb = HttpVerb.GET;
        request.BucketName = bucket;
        request.Key = key;

        return _s3.GetPreSignedURLAsync(request);
    }

    private GetPreSignedUrlRequest CreateBaseRequest()
    {
        var protocol = _config.UseHttps
            ? Protocol.HTTPS 
            : Protocol.HTTP;

        GetPreSignedUrlRequest request = new()
        {
            Expires = DateTime.UtcNow.AddSeconds(_config.Duration),
            Protocol = protocol,
        };
        
        return request;
    }
}

public sealed record StorageConfiguration
{
    public required string Url { get; init; }
    public required string Region { get; init; }
}

public sealed record PresignedUrlConfiguration
{
    public required int Duration { get; set; }
    public required bool UseHttps { get; set; }
}