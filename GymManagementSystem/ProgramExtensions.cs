using GymManagementSystem.Contexts;
using GymManagementSystem.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem
{
    public static class ProgramExtensions
    {
        public static async Task MigrateAndSeedingDatabaseAsync(this WebApplication app)
        {

            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

            var PendingMigrations = await dbContext.Database.GetPendingMigrationsAsync();

            if (PendingMigrations.Any())
            {
                await dbContext.Database.MigrateAsync();
                logger.LogInformation($"Apply {PendingMigrations.Count()} Pending Migrations");
            }

            var path = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "Files");
            await GymDataSeeding.SeedAsync(dbContext, path, logger);
        }
    }
}
