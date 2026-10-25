using System.Text.Json;
using GymManagement.DAL.DbContexts;
using GymManagement.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace GymManagement.DAL
{
    public static class GymDataSeeder
    {
        public static async Task SeedDataAsync(
            GymDbContext dbContext,
            string folderPath,
            ILogger logger,
            CancellationToken ct = default
        )
        {
            try
            {
                if (await dbContext.Plans.AsNoTracking().AnyAsync(ct))
                    return;

                var plans = LoadDataFromJsonFile<Plan>(folderPath, "plans.json");
                dbContext.Plans.AddRange(plans);

                var result = await dbContext.SaveChangesAsync(ct);
                if (result > 0)
                    logger.LogInformation($"Data is Loaded with count: {result}");
            }
            catch (Exception e)
            {
                logger.LogError(e, "Data is not Seeded");
                throw;
            }
        }

        private static IEnumerable<T> LoadDataFromJsonFile<T>(string folderPath, string fileName)
        {
            var dataPath = Path.Combine(folderPath, fileName);
            if (!File.Exists(dataPath))
                throw new FileNotFoundException("File is not exist");

            var data = File.ReadAllText(dataPath);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            return JsonSerializer.Deserialize<IEnumerable<T>>(data, options) ?? [];
        }
    }
}
