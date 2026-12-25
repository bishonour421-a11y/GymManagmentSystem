
using GymManagmentSystem.BLL.Common;
using GymManagmentSystem.BLL.Services.MemberShips.ViewModels;
using GymManagmentSystem.BLL.Services.Sessions.ViewModels;

namespace GymManagmentSystem.BLL.Services.MemberShipService.Interfaces;

public interface IMembershipService
{
    Task<Result<IEnumerable<MembershipViewModel>>> GetAllActiveMemberShipsAsync();
    Task<Result<IEnumerable<PlanSelectedViewModel>>> GetPlansForDropDownAsync();
    Task<Result<IEnumerable<MemberSelectedViewModel>>> GetMembersForDropDownAsync();
    Task<Result> CreateMemberShipAsync(CreateMembershipViewModel model);
    Task<Result> DeleteMemberShipAsync(int? id);
}
