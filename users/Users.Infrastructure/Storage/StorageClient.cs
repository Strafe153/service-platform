using System.Net.Http.Json;
using Microsoft.Extensions.Options;
using Users.Application.Abstractions;
using Users.Application.Models;

namespace Users.Infrastructure.Storage;

public sealed class StorageClient : IStorageClient
{
    private readonly HttpClient _client;
    private readonly StorageConfiguration _configuration;

    public StorageClient(HttpClient client, IOptions<StorageConfiguration> configuration)
    {
        _client = client;
        _configuration = configuration.Value;
    }

    public async Task<FetchStorageUrlResponse> GetPresignedUrl(string key, CancellationToken cancellationToken)
    {
        var response = await _client.GetAsync($"/{_configuration.Bucket}/{key}", cancellationToken);
        response.EnsureSuccessStatusCode();

        var url = await response.Content.ReadFromJsonAsync<string>(cancellationToken)
            ?? throw new InvalidOperationException("The fetch response is null");

        return new(url);
    }

    public async Task<UploadStorageUrlResponse> UploadAsync(string type, CancellationToken cancellationToken)
    {
        using var response = await _client.GetAsync(
            $"upload/{_configuration.Bucket}?type={type}",
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var uploadResponse = await response.Content.ReadFromJsonAsync<UploadStorageUrlResponse>(cancellationToken)
            ?? throw new InvalidOperationException("The upload response is null");

        return uploadResponse;
    }
}