
using GymManagmentSystem.DAL.Data.Contexts;
using GymManagmentSystem.DAL.Repositories.Classes;
using GymManagmentSystem.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace GymManagmentSystem.DAL.Extentions;

public static class DataAccessRegistration
{
    public static IServiceCollection AddDataAccess(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<GymDbContext>(options =>
        {
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
        });

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

        var assembly = Assembly.GetExecutingAssembly();

        var repositories = assembly.GetTypes()
            .Where(r => r is { IsClass: true, IsAbstract: false }
                        && r.Name.EndsWith("Repository")
                        && !r.IsGenericTypeDefinition);

        foreach (var repo in repositories)
        {
            var repoInterface = repo.GetInterfaces()
                .FirstOrDefault(r => r.Name == $"I{repo.Name}");

            if (repoInterface != null)
                services.AddScoped(repoInterface, repo);
        }

        return services;
    }
}
