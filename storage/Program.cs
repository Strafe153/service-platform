using Amazon.S3;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Storage;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.Configure<StorageConfiguration>(builder.Configuration.GetSection("Storage"));
builder.Services.Configure<PresignedUrlConfiguration>(builder.Configuration.GetSection("PresignedUrl"));

builder.Services.AddSingleton<PresignedUrlService>();

// When creating a github job, need to handle AWS_ env variables, which on the local machine are set globally
builder.Services.AddSingleton<IAmazonS3>(provider =>
{
    var options = provider.GetRequiredService<IOptions<StorageConfiguration>>().Value;

    AmazonS3Config config = new()
    {
        ServiceURL = options.Url,
        AuthenticationRegion = options.Region,
        ForcePathStyle = true,
    };

    return new AmazonS3Client(config);
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// UseHttpsRedirection() is not used, since the service is to be private

// Since the service is to be private, passing a bucket as a route parameter should NOT be a security concern
app.MapGet("/{bucket}/{key}", async (
    [FromServices] PresignedUrlService urlService,
    [FromRoute] string bucket,
    [FromRoute] string key) =>
{
    try
    {
        var url = await urlService.GetPresignedFetchUrl(bucket, key);
        return Results.Ok(url);
    }
    catch
    {
        return Results.InternalServerError("Failed to create a presigned URL for image uploading.");
    }
});

app.MapGet("/upload/{bucket}", async (
    [FromServices] PresignedUrlService urlService,
    [FromRoute] string bucket,
    [FromQuery] string type) =>
{
    try
    {
        var key = $"{Guid.CreateVersion7():N}";
        var url = await urlService.GetPresignedUploadUrl(bucket, key, type);

        return Results.Ok(new { key, url });
    }
    catch
    {
        return Results.InternalServerError("Failed to create a presigned URL for image fetching.");
    }
});

app.Run();

sealed record StorageConfiguration
{
    public required string Url { get; init; }
    public required string Region { get; init; }
}

sealed record PresignedUrlConfiguration
{
    public required int Duration { get; set; }
    public required bool UseHttps { get; set; }
}