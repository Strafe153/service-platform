using System.Text.Json.Serialization;

namespace Users.Api.Configurations.Authorization;

public class KeycloakAdminOptions
{
    [JsonPropertyName(KeycloakConstants.Options.Realm)]
    public required string Realm { get; set; }

    [JsonPropertyName(KeycloakConstants.Options.AuthServerUrl)]
    public required string AuthServerUrl { get; set; }

    [JsonPropertyName(KeycloakConstants.Options.SslRequired)]
    public required string SslRequired { get; set; }

    [JsonPropertyName(KeycloakConstants.Options.Resource)]
    public required string Resource { get; set; }

    [JsonPropertyName(KeycloakConstants.Options.VerifyTokenAudience)]
    public bool VerifyTokenAudience { get; set; }

    [JsonPropertyName(KeycloakConstants.Options.Credentials)]
    public required KeycloakCredentials Credentials { get; set; }
}
