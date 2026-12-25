
using GymManagmentSystem.BLL.Common;
using GymManagmentSystem.BLL.Services.Analytics.Interfaces;
using GymManagmentSystem.BLL.Services.Analytics.ViewModels;
using GymManagmentSystem.DAL.Models;
using GymManagmentSystem.DAL.Repositories.Interfaces;

namespace GymManagmentSystem.BLL.Services.Analytics.Calsses;

public class AnalyticsService : IAnalyticsService
{
    private readonly IUnitOfWork _unitOfWork;
    public AnalyticsService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<AnalyticsViewModel>> GetDataAsync()
    {
        var now = DateTime.Now;
        var model = new AnalyticsViewModel()
        {
            TotalMembers = await _unitOfWork.GetRepository<Member>().CountAsync(),
            ActiveMembers = await _unitOfWork.GetRepository<MemberShip>().CountAsync(x => x.EndDate > now),
            TotalTrainers = await _unitOfWork.GetRepository<Trainer>().CountAsync(),
            UpcomingSessions = await _unitOfWork.GetRepository<Session>().CountAsync(x => x.StartDate > now),
            OngoingSessions = await _unitOfWork.GetRepository<Session>().CountAsync(x => x.StartDate <= now && x.EndDate >= now),
            CompletedSessions = await _unitOfWork.GetRepository<Session>().CountAsync(x => x.EndDate < now)
        };

        return Result<AnalyticsViewModel>.Ok(model);
    }
}
