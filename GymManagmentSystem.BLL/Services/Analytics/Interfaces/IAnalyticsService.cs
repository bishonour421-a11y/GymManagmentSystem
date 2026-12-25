
using GymManagmentSystem.BLL.Common;
using GymManagmentSystem.BLL.Services.Analytics.ViewModels;

namespace GymManagmentSystem.BLL.Services.Analytics.Interfaces;

public interface IAnalyticsService
{
    public Task<Result<AnalyticsViewModel>> GetDataAsync();
}
