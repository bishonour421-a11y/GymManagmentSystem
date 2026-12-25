using GymManagmentSystem.BLL.Common;
using GymManagmentSystem.BLL.Services.Analytics.Interfaces;
using GymManagmentSystem.BLL.Services.Analytics.ViewModels;
using Microsoft.AspNetCore.SignalR;

namespace GymManagmentSystem.PL.Hubs;

public class AnalyticsNotifier : IAnalyticsNotifier
{
    private readonly IHubContext<AnalyticsHub> _hubContext;
    private readonly ILogger<AnalyticsNotifier> _logger;
    public AnalyticsNotifier(IHubContext<AnalyticsHub> hubContext, ILogger<AnalyticsNotifier> logger)
    {
        _hubContext = hubContext;
        _logger = logger;
    }

    public async Task NotifyAnalyticsChangedAsync()
    {
        try
        {
            await _hubContext.Clients.All.SendAsync("AnalyticsUpdated");
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to send analytics notification");
        }
    }
}
