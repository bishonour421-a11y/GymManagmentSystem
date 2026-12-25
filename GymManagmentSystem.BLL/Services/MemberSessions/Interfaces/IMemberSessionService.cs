using GymManagmentSystem.BLL.Common;
using GymManagmentSystem.BLL.Services.MemberShips.ViewModels;
using GymManagmentSystem.BLL.Services.MemerSessions.ViewModels;
using GymManagmentSystem.BLL.Services.Sessions.ViewModels;

namespace GymManagmentSystem.BLL.Services.MemerSessions.Interfaces;

public interface IMemberSessionService
{
    Task<Result<IEnumerable<SessionViewModel>>> GetAllSessionsAsync();
    Task<Result<IEnumerable<MemberForSessionViewModel>>> GetMembersForUpComingSessionByIdAsync(int sessionId);
    Task<Result<IEnumerable<MemberForSessionViewModel>>> GetMembersForOngoingSessionByIdAsync(int sessionId);
    Task<Result<IEnumerable<MemberSelectedViewModel>>> GetMembersForDropDownAsync(int sessionId);
    Task<Result> CreateBookingAsync(CreateBookingViewModel model);
    Task<Result> CancelBookingAsync (int memberId, int sessionId);
    Task<Result> MarkAsAttendedAsync(int memberId, int sessionId);
}
