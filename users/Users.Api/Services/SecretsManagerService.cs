using System.Text.Json;
using Amazon.Extensions.NETCore.Setup;
using Amazon.SecretsManager;
using Amazon.SecretsManager.Model;
using Users.Api.Exceptions;

namespace Users.Api.Services;

public class SecretsManagerService(IAmazonSecretsManager manager)
{
    public async Task<T> GetConfigAsync<T>(string secretId)
    {
        var configString = await GetConfigAsync(secretId);

        var config = JsonSerializer.Deserialize<T>(configString)
            ?? throw new ConfigException($"Failed to deserialize configuration by key \"{secretId}\"");        
    
        return config;
    }

    public async Task<string> GetConfigAsync(string secretId)
    {
        GetSecretValueRequest request = new()
        {
            SecretId = secretId,
        };

        var response = await manager.GetSecretValueAsync(request)
            ?? throw new ConfigurationException($"Configuration by key \"{secretId}\" not found");

        if (string.IsNullOrEmpty(response.SecretString))
        {
            throw new ConfigurationException($"Configuration by key \"{secretId}\" is empty");
        }

        return response.SecretString;
    }
}
