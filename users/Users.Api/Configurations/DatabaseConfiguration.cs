using Microsoft.EntityFrameworkCore;
using Users.Api.Services;
using Users.Infrastructure;

namespace Users.Api.Configurations;

public static class DatabaseConfiguration
{
    public static async Task ConfigureDatabaseAsync(
        this IServiceCollection services,
        SecretsManagerService secretsService)
    {
        var dbConnectionString = await secretsService.GetConfigAsync(ConfigConstants.Database);
        services.AddDbContext<DatabaseContext>(o => o.UseNpgsql(dbConnectionString));
    }

    public static async Task RunDatabaseMigrationsAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        using var context = scope.ServiceProvider.GetRequiredService<DatabaseContext>();

        var pendingMigrations = await context.Database.GetPendingMigrationsAsync();

        if (pendingMigrations.Any())
        {
            await context.Database.MigrateAsync();
        }
    }
}
