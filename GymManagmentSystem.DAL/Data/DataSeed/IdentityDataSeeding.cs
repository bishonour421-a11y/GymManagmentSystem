
using GymManagmentSystem.DAL.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace GymManagmentSystem.DAL.Data.DataSeed;

public class IdentityDataSeeding
{
    public static async Task SeedIdentityData(RoleManager<IdentityRole> roleManager,
        UserManager<ApplicationUser> userManager, ILogger logger, string? adminPassword)
    {
        var hasUsers = await userManager.Users.AnyAsync();
        var hasRoles = await roleManager.Roles.AnyAsync();

        if (hasUsers && hasRoles) return;

        if (!hasUsers && string.IsNullOrWhiteSpace(adminPassword))
        {
            logger.LogError("SeedAdminPassword is missing, users were not created");
            return;
        }

        if (!hasRoles)
        {
            var roles = new List<IdentityRole>()
            {
                new IdentityRole("SuperAdmin"),
                new IdentityRole("Admin")
            };

            foreach (var role in roles)
            {
                if(!await roleManager.RoleExistsAsync(role.Name!))
                {
                    var roleResult = await roleManager.CreateAsync(role);

                    if(!roleResult.Succeeded)
                    {
                        logger.LogError("Failed To Create Role");
                    }
                }
            }
        }

        if(!hasUsers)
        {
            var MainAdmin = new ApplicationUser()
            {
                FirstName = "Beshoy",
                LastName = "Nour",
                Email = "SuperAdmin@gym.demo",
                UserName = "BeshoyNour",
                PhoneNumber = "01234567890"
            };

            await userManager.CreateAsync(MainAdmin, adminPassword!);
            await userManager.AddToRoleAsync(MainAdmin, "SuperAdmin");

            var Admin = new ApplicationUser()
            {
                FirstName = "Ahmed",
                LastName = "Omar",
                Email = "Admin@gym.demo",
                UserName = "AhmedOmar",
                PhoneNumber = "01209876543"
            };

            await userManager.CreateAsync(Admin, adminPassword!);
            await userManager.AddToRoleAsync(Admin, "Admin");
        }
    }
}
