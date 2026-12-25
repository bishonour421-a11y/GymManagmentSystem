using Serilog;
using Serilog.Events;

namespace GymManagmentSystem.PL.Extentions;

public static class LoggingExtension
{
    public static WebApplicationBuilder AddAppLogging(this WebApplicationBuilder builder)
    {
        builder.Host.UseSerilog((context, services, config) => config
            .MinimumLevel.Information()
            .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
            .MinimumLevel.Override("Microsoft.Hosting.Lifetime", LogEventLevel.Information)
            .Enrich.FromLogContext()
            .WriteTo.Console()

            .WriteTo.Logger(lc => lc
                .Filter.ByIncludingOnly(e => e.Level < LogEventLevel.Error)
                .WriteTo.File("Logs/info-.txt",
                    rollingInterval: RollingInterval.Day,
                    retainedFileCountLimit: 30))

            .WriteTo.Logger(lc => lc
                .Filter.ByIncludingOnly(e => e.Level >= LogEventLevel.Error)
                .WriteTo.File("Logs/errors-.txt",
                    rollingInterval: RollingInterval.Day,
                    retainedFileCountLimit: 90)));

        return builder;
    }
}
