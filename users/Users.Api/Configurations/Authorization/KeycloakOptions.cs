using System.Text.Json.Serialization;
using Keycloak.AuthServices.Authorization;

namespace Users.Api.Configurations.Authorization;

public class KeycloakOptions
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

    [JsonPropertyName(KeycloakConstants.Options.EnableRolesMapping)]
    public RolesClaimTransformationSource EnableRolesMapping { get; set; }

    [JsonPropertyName(KeycloakConstants.Options.RoleClaimType)]
    public required string RoleClaimType { get; set; }
}

