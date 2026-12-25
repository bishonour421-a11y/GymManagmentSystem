using AutoMapper;
using GymManagmentSystem.BLL.Common;
using GymManagmentSystem.BLL.Services.MemberShips.ViewModels;
using GymManagmentSystem.BLL.Services.MemberShipService.Interfaces;
using GymManagmentSystem.DAL.Models;
using GymManagmentSystem.DAL.Repositories.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystem.BLL.Services.MemberShips.Classes;

public class MembershipService : IMembershipService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public MembershipService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result> CreateMemberShipAsync(CreateMembershipViewModel model)
    {
        try
        {
            if (model == null)
                return Result.NotFound("Model Is Not Found");

            var member = await _unitOfWork.GetRepository<Member>().GetByIdAsync(model.MemberId);

            if (member == null)
                return Result.NotFound("Member Is Not Found");

            var plan = await _unitOfWork.GetRepository<Plan>().GetByIdAsync(model.PlanId);

            if (plan == null)
                return Result.NotFound("Plan Is Not Found");

            if (!plan.IsActive)
                return Result.Fail("Plan Is Not Active");

            var hasActiveMemberShip = await _unitOfWork.memberShipRepository
                                                 .GetAll()
                                                 .AnyAsync(x => x.MemberId == model.MemberId && x.EndDate > DateTime.Now);

            if (hasActiveMemberShip)
                return Result.Fail("Member Already Has an Active MemberShip");
         
            var mapped = _mapper.Map<MemberShip>(model);
            mapped.EndDate = mapped.CreatedAt.AddDays(plan.DurationDays);

            await _unitOfWork.memberShipRepository.AddAsync(mapped);

            var result = await _unitOfWork.SaveChangesAsync() > 0;

            return result ? Result.Ok() : Result.Fail("MemberShip Not Added");
        }
        catch
        {
            return Result.Fail("Internal Server Error");
        }
    }

    public async Task<Result> DeleteMemberShipAsync(int? id)
    {
        try
        {
            if (id == null || id.Value == 0)
                return Result.NotFound("Id Not Found");

            var memberShip = await _unitOfWork.memberShipRepository.GetByIdAsync(id.Value);

            if (memberShip == null)
                return Result.NotFound("MemberShip Not Found");

            if (!memberShip.IsActive)
                return Result.Fail("Only Active MemberShips Can Be Cancelled");

            await _unitOfWork.memberShipRepository.DeleteAsync(memberShip);

            var result = await _unitOfWork.SaveChangesAsync() > 0;

            return result ? Result.Ok() : Result.Fail("MemberShip is Not Deleted");
        }
        catch
        {
            return Result.Fail("Internal Server Error");
        }
    }

    public async Task<Result<IEnumerable<MembershipViewModel>>> GetAllActiveMemberShipsAsync()
    {
        var memberShips = await _unitOfWork.memberShipRepository.GetActiveMemberShipsWithRelatedDataAsync();

        var mapped = _mapper.Map<IEnumerable<MembershipViewModel>>(memberShips);

        return Result<IEnumerable<MembershipViewModel>>.Ok(mapped);
    }

    public async Task<Result<IEnumerable<MemberSelectedViewModel>>> GetMembersForDropDownAsync()
    {
        var members = _unitOfWork.memberRepository.GetAll();

        var mapped = _mapper.Map<IEnumerable<MemberSelectedViewModel>>(members);

        return Result<IEnumerable<MemberSelectedViewModel>>.Ok(mapped);
    }

    public async Task<Result<IEnumerable<PlanSelectedViewModel>>> GetPlansForDropDownAsync()
    {
        var plans = _unitOfWork.GetRepository<Plan>().GetAll().Where(x => x.IsActive);

        var mapped = _mapper.Map<IEnumerable<PlanSelectedViewModel>>(plans);

        return Result<IEnumerable<PlanSelectedViewModel>>.Ok(mapped);
    }
}
