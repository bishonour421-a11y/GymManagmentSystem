using GymManagmentSystem.DAL.Data.Contexts;
using GymManagmentSystem.DAL.Data.DataSeed;
using GymManagmentSystem.DAL.Models;
using GymManagmentSystem.MVC;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystem.PL.Extentions;

public static class ProgramExtention
{
    public static async Task SeedDateAndApplyPendingMigrations(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();

        var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        var pendingMigrations = await dbContext.Database.GetPendingMigrationsAsync();

        if (pendingMigrations.Any())
            await dbContext.Database.MigrateAsync();

        var seedFolderPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "SeedData", "PlanModel");

        await PlanDataSeeding.SeedDataAsync(dbContext, seedFolderPath, logger);

        await IdentityDataSeeding.SeedIdentityData(roleManager, userManager, logger, app.Configuration["SeedAdminPassword"]);

        var demoPassword = app.Configuration["DemoPassword"];

        if (!string.IsNullOrWhiteSpace(demoPassword))
        {
            var demoUser = await userManager.FindByEmailAsync("Admin@gym.demo");

            if (demoUser != null && !await userManager.CheckPasswordAsync(demoUser, demoPassword))
            {
                demoUser.PasswordHash = userManager.PasswordHasher.HashPassword(demoUser, demoPassword);
                await userManager.UpdateSecurityStampAsync(demoUser);
            }
        }
    }
}
