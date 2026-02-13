using E_Commerce.Domain.Contracts;
using E_Commerce.Persistence.Data.DbContexts;
using E_Commerce.Persistence.IdentityData.DbContexts;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace E_Commerce.Wep.Extensions;

public static class WebApplicationRegistration
{
    public static async Task<WebApplication> MigrateDatabaseAsync(this WebApplication app)
    {
       await using var scope = app.Services.CreateAsyncScope();
        var dbContextService = scope.ServiceProvider.GetRequiredService<StoreDbContext>();
        var pendingMigrations = await dbContextService.Database.GetPendingMigrationsAsync();
        if (pendingMigrations.Any())
        {
            await dbContextService.Database.MigrateAsync();
        }
        return app;
    }
    public static async Task<WebApplication> MigrateIdentityDatabaseAsync(this WebApplication app)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var dbContextService = scope.ServiceProvider.GetRequiredService<StoreIdentityDbContext>();
        var pendingMigrations = await dbContextService.Database.GetPendingMigrationsAsync();
        if (pendingMigrations.Any())
        {
            await dbContextService.Database.MigrateAsync();
        }
        return app;
    }
    public static async Task<WebApplication> SeedDatabase(this WebApplication app)
    {
       await using var scope = app.Services.CreateAsyncScope();
        var dataInitializer = scope.ServiceProvider.GetRequiredKeyedService<IDataInitializer>("Default");
       await dataInitializer.InitializeAsync();
        return app;
    }
    public static async Task<WebApplication> SeedIdentityDatabase(this WebApplication app)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var dataInitializer = scope.ServiceProvider.GetRequiredKeyedService<IDataInitializer>("Identity");
        await dataInitializer.InitializeAsync();
        return app;
    }

}
