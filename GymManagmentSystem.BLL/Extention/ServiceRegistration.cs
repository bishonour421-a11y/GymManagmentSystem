
using GymManagmentSystem.BLL.Services.Members.Classes;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace GymManagmentSystem.BLL.Extention;

public static class ServiceRegistration
{
    public static IServiceCollection AddBLLServices(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        var implementations = assembly.GetTypes().
            Where(i => i is { IsClass: true, IsAbstract: false } && i.Name.EndsWith("Service"));

        foreach (var implementation in implementations)
        {
            var serviceInterface = implementation.GetInterfaces()
                .FirstOrDefault(i => i.Name == $"I{implementation.Name}");

            if (serviceInterface != null)
                services.AddScoped(serviceInterface, implementation);
        }

        return services;
    }
}
