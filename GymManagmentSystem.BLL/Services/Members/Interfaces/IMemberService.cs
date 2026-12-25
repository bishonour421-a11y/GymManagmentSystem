
using GymManagmentSystem.BLL.Common;
using GymManagmentSystem.BLL.Services.Members.ViewModels;
namespace GymManagmentSystem.BLL.Services.Members.Interfaces;

public interface IMemberService
{
    public Result<IEnumerable<MemberViewModel>> GetMembersAsync();
    public Task<Result> CreateMemberAsync(CreateMemberViewModel model);
    public Task<Result<MemberDetailsViewModel?>> GetMemberAsync(int? id);
    public Task<Result<HealthRecordViewModel?>> GetMemberHealthRecordAsync(int? id);
    public Task<Result<MemberUpdateViewModel?>> GetMemberToUpdateAsync(int? id);
    public Task<Result> UpdateMemberAsync(MemberUpdateViewModel model);
    public Task<Result> DeleteMemberAsync(int? id);
}
