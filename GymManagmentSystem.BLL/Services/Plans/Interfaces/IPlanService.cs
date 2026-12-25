
using GymManagmentSystem.BLL.Common;
using GymManagmentSystem.BLL.Services.Plans.ViewModels;

namespace GymManagmentSystem.BLL.Services.Plans.Interfaces;

public interface IPlanService
{
    Task<Result<IEnumerable<PlanViewModel>>> GetPlansAsync();
    Task<Result<PlanDetailsViewModel?>> GetPlanAsync(int? id);
    Task<Result<PlanUpdateViewModel?>> GetPlanToUpdateAsync(int? id);
    Task<Result> UpdatePlanAsync(PlanUpdateViewModel model);
    Task<Result> TogglePlanStatusAsync(int? id);
}
