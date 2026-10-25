using GymManagement.DAL;
using GymManagement.DAL.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.PL
{
    public static class AppExtensions
    {
        public static async Task SeedDataAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();

            var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

            var pendingMigrations = await dbContext.Database.GetPendingMigrationsAsync();
            if (pendingMigrations.Any())
            {
                logger.LogInformation($"Applying {pendingMigrations.Count()} Pendnig Migrations");
                await dbContext.Database.MigrateAsync();
            }

            var folderPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "files");
            await GymDataSeeder.SeedDataAsync(dbContext, folderPath, logger);
        }
    }
}
