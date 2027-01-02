using System.Text.Json.Serialization;

namespace Users.Api.Configurations.Authorization;

public class KeycloakCredentials
{
    [JsonPropertyName(KeycloakConstants.Options.Secret)]
    public required string Secret { get; set; }
}
