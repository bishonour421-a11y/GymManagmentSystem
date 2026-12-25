
using AutoMapper;
using GymManagmentSystem.BLL.Common;
using GymManagmentSystem.BLL.Services.Plans.Interfaces;
using GymManagmentSystem.BLL.Services.Plans.ViewModels;
using GymManagmentSystem.DAL.Models;
using GymManagmentSystem.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystem.BLL.Services.Plans.Classes;

public class PlanService : IPlanService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public PlanService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public async Task<Result<IEnumerable<PlanViewModel>>> GetPlansAsync()
    {
        var plans = _unitOfWork.GetRepository<Plan>().GetAll();

        var mapped = _mapper.Map<IEnumerable<PlanViewModel>>(plans);

        return Result<IEnumerable<PlanViewModel>>.Ok(mapped);
    }
    public async Task<Result<PlanDetailsViewModel?>> GetPlanAsync(int? id)
    {
        if (id == null || id.Value <= 0)
            return Result<PlanDetailsViewModel?>.NotFound("Id Not Found");

        var plan = await _unitOfWork.GetRepository<Plan>().GetByIdAsync(id.Value);

        if (plan == null)
            return Result<PlanDetailsViewModel?>.NotFound("Plan Not Found");

        var mapped = _mapper.Map<PlanDetailsViewModel>(plan);

        return Result<PlanDetailsViewModel?>.Ok(mapped);
    }

    public async Task<Result<PlanUpdateViewModel?>> GetPlanToUpdateAsync(int? id)
    {
        if (id == null || id.Value <= 0)
            return Result<PlanUpdateViewModel?>.NotFound("Id Not Found");

        var plan = await _unitOfWork.GetRepository<Plan>().GetByIdAsync(id.Value);

        if (plan == null)
            return Result<PlanUpdateViewModel?>.NotFound("Plan Not Found");

        var mapped = _mapper.Map<PlanUpdateViewModel>(plan);
        return Result<PlanUpdateViewModel?>.Ok(mapped);
    }

    public async Task<Result> UpdatePlanAsync(PlanUpdateViewModel model)
    {
        try
        {
            if (model == null)
                return Result.Fail("Model Not Found");

            var memberShips = _unitOfWork.GetRepository<MemberShip>().GetAll();

            bool hasActiveMemberships = memberShips.Any(x => x.PlanId == model.Id && x.EndDate > DateTime.Now);
            if (hasActiveMemberships)
                return Result.Validation("Can Not Update Because this Session Has Active Membership");

            var plan = await _unitOfWork.GetRepository<Plan>().GetByIdAsync(model.Id);

            if (plan == null)
                return Result.NotFound("Plan Not Found");

            var mapped = _mapper.Map(model, plan);

            await _unitOfWork.GetRepository<Plan>().UpdateAsync(mapped);

            var result = await _unitOfWork.SaveChangesAsync() > 0;
            return result ? Result.Ok() : Result.Fail("Plan Not Updated");
        }
        catch
        {
            return Result.Fail("Internal Server Error");
        }
    }

    public async Task<Result> TogglePlanStatusAsync(int? id)
    {
        if (id == null || id.Value <= 0)
            return Result.NotFound("Id Not Found");

        var plan = await _unitOfWork.GetRepository<Plan>().GetByIdAsync(id.Value);

        if(plan == null)
            return Result.NotFound("Plan Not Found");

        plan.IsActive = !plan.IsActive;

        var result = await _unitOfWork.SaveChangesAsync() > 0;

        return result ? Result.Ok() : Result.Fail("Failed to update plan status");
    }
}
