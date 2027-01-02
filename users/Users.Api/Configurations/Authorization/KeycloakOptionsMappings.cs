using Keycloak.AuthServices.Authentication;
using Keycloak.AuthServices.Authorization;
using Keycloak.AuthServices.Authorization.AuthorizationServer;
using Keycloak.AuthServices.Sdk;

namespace Users.Api.Configurations.Authorization;

public static class KeycloakOptionsMappings
{
    extension(KeycloakAuthenticationOptions authOptions)
    {
        public void Update(KeycloakOptions options)
        {
            authOptions.Realm = options.Realm;
            authOptions.AuthServerUrl = options.AuthServerUrl;
            authOptions.SslRequired = options.SslRequired;
            authOptions.Resource = options.Resource;
            authOptions.VerifyTokenAudience = options.VerifyTokenAudience;
            authOptions.Credentials.Secret = options.Credentials.Secret;
            authOptions.RoleClaimType = options.RoleClaimType;
        }
    }

    extension(KeycloakAuthorizationOptions authOptions)
    {
        public void Update(KeycloakOptions options)
        {
            authOptions.Realm = options.Realm;
            authOptions.AuthServerUrl = options.AuthServerUrl;
            authOptions.SslRequired = options.SslRequired;
            authOptions.Resource = options.Resource;
            authOptions.VerifyTokenAudience = options.VerifyTokenAudience;
            authOptions.Credentials.Secret = options.Credentials.Secret;
            authOptions.EnableRolesMapping = options.EnableRolesMapping;
            authOptions.RoleClaimType = options.RoleClaimType;
        }
    }

    extension(KeycloakAuthorizationServerOptions serverOptions)
    {
        public void Update(KeycloakOptions options)
        {
            serverOptions.Realm = options.Realm;
            serverOptions.AuthServerUrl = options.AuthServerUrl;
            serverOptions.SslRequired = options.SslRequired;
            serverOptions.Resource = options.Resource;
            serverOptions.VerifyTokenAudience = options.VerifyTokenAudience;
            serverOptions.Credentials.Secret = options.Credentials.Secret;
        }
    }

    extension(KeycloakAdminClientOptions clientOptions)
    {
        public void Update(KeycloakAdminOptions options)
        {
            clientOptions.Realm = options.Realm;
            clientOptions.AuthServerUrl = options.AuthServerUrl;
            clientOptions.SslRequired = options.SslRequired;
            clientOptions.Resource = options.Resource;
            clientOptions.VerifyTokenAudience = options.VerifyTokenAudience;
            clientOptions.Credentials.Secret = options.Credentials.Secret;
        }
    }
}
