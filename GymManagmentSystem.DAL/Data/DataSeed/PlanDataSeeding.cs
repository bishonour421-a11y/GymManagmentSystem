
using GymManagmentSystem.DAL.Data.Contexts;
using GymManagmentSystem.DAL.Models;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace GymManagmentSystem.DAL.Data.DataSeed;

public static class PlanDataSeeding
{
    public static async Task SeedDataAsync(GymDbContext dbContext, string SeedFolderPath, ILogger logger)
    {
        try
        {
            if (!dbContext.Plans.Any())
            {
                var plans = LoadDataFromJsonFile<Plan>(SeedFolderPath, "plans.json");

                if(plans.Any())
                {
                    dbContext.Plans.AddRange(plans);
                    logger.LogInformation($"Plan Seeded with count = {plans.Count}");
                }

                if (dbContext.ChangeTracker.HasChanges())
                    await dbContext.SaveChangesAsync();
                else
                    logger.LogInformation("Plan Seeded Already");
            }

        }
        catch(Exception ex)
        {
            logger.LogError(ex, "Plan Data Seeding Faild");
            throw;
        }
    }

    private static List<T> LoadDataFromJsonFile<T>(string FoldelPath, string FileName)
    {
        // C:\.NET\MVC\Demo\GymManagmentSystem\GymManagmentSystem.MVC\wwwroot\SeedData\PlanModel\
        // plans.json
        // C:\.NET\MVC\Demo\GymManagmentSystem\GymManagmentSystem.MVC\wwwroot\SeedData\PlanModel\plans.json

        var filePath = Path.Combine(FoldelPath, FileName);

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"Seed Date File Not Found {filePath}");
        } 


        var date = File.ReadAllText(filePath);

        var returnedData = JsonSerializer.Deserialize<List<T>>(date, new JsonSerializerOptions()
        {
            PropertyNameCaseInsensitive = true,
        });


        return returnedData ?? [];
    }
}
