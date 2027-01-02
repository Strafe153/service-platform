using Duende.AccessTokenManagement;
using Keycloak.AuthServices.Authentication;
using Keycloak.AuthServices.Authorization;
using Keycloak.AuthServices.Sdk;
using Users.Api.Services;
using KeycloakConfigConstants = Keycloak.AuthServices.Common.KeycloakConstants;

namespace Users.Api.Configurations.Authorization;

public static class KeycloakConfigurations
{
    public static async Task ConfigureKeycloakAsync(
        this IServiceCollection services,
        SecretsManagerService secretsService)
    {
        var options = await secretsService.GetConfigAsync<KeycloakOptions>(ConfigConstants.Keycloak);
        
        services.AddKeycloakWebApiAuthentication(o => o.Update(options));

        services.Configure<KeycloakAuthenticationOptions>(o => o.Update(options));

        ConfigureAuthorization(services, options);
        await ConfigureClientAsync(services, secretsService);
    }

    private static void ConfigureAuthorization(
        IServiceCollection services,
        KeycloakOptions options)
    {
        services
            .AddAuthorization()
            .AddKeycloakAuthorization(o => o.Update(options))
            .AddAuthorizationBuilder()
            .AddPolicy(KeycloakConstants.Policies.AdminOnly, p =>
            {
                string[] roles = [KeycloakConstants.Roles.Admin];
                p.RequireResourceRolesForClient(options.Resource, roles);
            });

        services.AddAuthorizationServer(o => o.Update(options));
    }

    private static async Task ConfigureClientAsync(IServiceCollection services, SecretsManagerService secretsService)
    {
        services.AddDistributedMemoryCache();
    
        var keycloakOptions = await secretsService
            .GetConfigAsync<KeycloakAdminOptions>(ConfigConstants.KeycloakAdmin);

        services
            .AddClientCredentialsTokenManagement()
            .AddClient(ConfigConstants.Keycloak, client =>
            {
                client.ClientId = ClientId.Parse(keycloakOptions.Resource);
                client.ClientSecret = ClientSecret.Parse(keycloakOptions.Credentials.Secret);

                var tokenEndpoint = $"{keycloakOptions.AuthServerUrl}realms/{keycloakOptions.Realm}/{KeycloakConfigConstants.TokenEndpointPath }";
                client.TokenEndpoint = new Uri(tokenEndpoint);
            });

        services
            .AddKeycloakAdminHttpClient(options =>
            {
                options.Realm = keycloakOptions.Realm;
                options.AuthServerUrl = keycloakOptions.AuthServerUrl;
                options.SslRequired = keycloakOptions.SslRequired;
                options.Resource = keycloakOptions.Resource;
                options.VerifyTokenAudience = keycloakOptions.VerifyTokenAudience;
                options.Credentials.Secret = keycloakOptions.Credentials.Secret;
            })
            .AddClientCredentialsTokenHandler(ClientCredentialsClientName.Parse(ConfigConstants.Keycloak));
    }
}
