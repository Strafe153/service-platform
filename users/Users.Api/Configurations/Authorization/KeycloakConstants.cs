namespace Users.Api.Configurations.Authorization;

public static class KeycloakConstants
{
    public const string Id = "id";

    public static class Roles
    {
        public const string Admin = "admin";
    }

    public static class Policies
    {
        public const string AdminOnly = "admin-only";
    }

    public static class Options
    {
        public const string Realm = "realm";
        public const string AuthServerUrl = "auth-server-url";
        public const string SslRequired = "ssl-required";
        public const string Resource = "resource";
        public const string VerifyTokenAudience = "verify-token-audience";
        public const string Credentials = "credentials";
        public const string Secret = "secret";
        public const string EnableRolesMapping = "enableRolesMapping";
        public const string RoleClaimType = "roleClaimType";
    }
}
