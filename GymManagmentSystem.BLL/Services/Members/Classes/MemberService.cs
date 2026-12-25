
using AutoMapper;
using GymManagmentSystem.BLL.Common;
using GymManagmentSystem.BLL.Services.Analytics.Interfaces;
using GymManagmentSystem.BLL.Services.Attachment.Interfaces;
using GymManagmentSystem.BLL.Services.Members.Interfaces;
using GymManagmentSystem.BLL.Services.Members.ViewModels;
using GymManagmentSystem.DAL.Models;
using GymManagmentSystem.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystem.BLL.Services.Members.Classes;

public class MemberService : IMemberService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IAttachmentService _attachmentService;
    private readonly IAnalyticsNotifier _analyticsNotifier;
    public MemberService(IUnitOfWork unitOfWork, IMapper mapper, IAttachmentService attachmentService, IAnalyticsNotifier analyticsNotifier)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _attachmentService = attachmentService;
        _analyticsNotifier = analyticsNotifier;
    }

    public async Task<Result> CreateMemberAsync(CreateMemberViewModel model)
    {
        try
        {
            var members = _unitOfWork.GetRepository<Member>().GetAll();

            bool IsNotUniquePhone = members.Any(x => x.Phone == model.Phone);
            bool IsNotUniqueEmail = members.Any(x => x.Email == model.Email);


            if (IsNotUniqueEmail)
                return Result.Fail("Email Already Exist");

            if (IsNotUniquePhone)
                return Result.Fail("Phone Already Exist");

            var photoNameResult = await _attachmentService.UploadAsync(model.PhotoFile.OpenReadStream(), model.PhotoFile.FileName, "MemberPhotos");

            if(!photoNameResult.success)
            {
                return Result.Validation(photoNameResult.error);
            }

            var member = _mapper.Map<Member>(model);
            member.Photo = photoNameResult.value;            

            await _unitOfWork.GetRepository<Member>().AddAsync(member);

            var result = await _unitOfWork.SaveChangesAsync() > 0;
            await _analyticsNotifier.NotifyAnalyticsChangedAsync();

            if(result)
            {
                return Result.Ok();
            }
            _attachmentService.Delete(photoNameResult.value, "MemberPhotos");
            return Result.Fail("Member is Not Added");
        }
        catch
        {
            _attachmentService.Delete(model.PhotoFile.FileName, "MemberPhotos");
            return Result.Fail("Internal Server Error");
        }
    }

    public async Task<Result> DeleteMemberAsync(int? id)
    {
        try
        {
            if (id == null || id.Value == 0)
                return Result.Fail("Id Not Found");

            var member = await _unitOfWork.GetRepository<Member>().GetByIdAsync(id.Value);

            if (member == null)
                return Result.Fail("Member Not Found");

            await _unitOfWork.GetRepository<Member>().DeleteAsync(member);

            var result = await _unitOfWork.SaveChangesAsync() > 0;
            await _analyticsNotifier.NotifyAnalyticsChangedAsync();

            return result ? Result.Ok() : Result.Fail("Member is Not Deleted");
        }
        catch
        {
            return Result.Fail("Internal Server Error");
        }
    }

    public async Task<Result<MemberDetailsViewModel?>> GetMemberAsync(int? id)
    {
        if (id == null || id.Value == 0)
            return Result<MemberDetailsViewModel?>.Fail("Id Not Found");

        var member = await _unitOfWork.GetRepository<Member>().GetByIdAsync(id.Value);

        if (member == null)
            return Result<MemberDetailsViewModel?>.Fail("Member Not Found");

        var model = _mapper.Map<MemberDetailsViewModel>(member);

        var memberShips = _unitOfWork.GetRepository<MemberShip>().GetAll().Where(x => x.MemberId == id).ToList();
        
        if (memberShips.Any())
        {
            var memberShipIsActive = memberShips.Where(x => x.IsActive).FirstOrDefault();

            if (memberShipIsActive != null)
            {
                model.MemberShipStartDate = memberShipIsActive.CreatedAt.ToString("d/M/yyyy");
                model.MemberShipEndtDate = memberShipIsActive.EndDate.ToString("d/M/yyyy");

                 
                var plan = await _unitOfWork.GetRepository<Plan>().GetByIdAsync(memberShipIsActive.PlanId);

                if (plan != null)
                    model.PlanName = plan.Name;
            }    
        }
        return Result<MemberDetailsViewModel?>.Ok(model);
    }

    public async Task<Result<HealthRecordViewModel?>> GetMemberHealthRecordAsync(int? id)
    {
        if (id == null || id.Value == 0)
            return Result<HealthRecordViewModel?>.Fail("Id Not Found");

        var healthRecord = await _unitOfWork.GetRepository<HealthRecord>()
                                            .GetAll()
                                            .Where(x => x.MemberId == id)
                                            .FirstOrDefaultAsync();

        if (healthRecord == null)
            return Result<HealthRecordViewModel?>.Fail("Health Record Not Found");

        var healthRecordViewModel = _mapper.Map<HealthRecordViewModel>(healthRecord);
        return Result<HealthRecordViewModel?>.Ok(healthRecordViewModel);
    }

    public Result<IEnumerable<MemberViewModel>> GetMembersAsync()
    {
        var members = _unitOfWork.GetRepository<Member>().GetAll();

        return Result<IEnumerable<MemberViewModel>>.Ok(_mapper.Map<IEnumerable<MemberViewModel>>(members));
    }

    public async Task<Result<MemberUpdateViewModel?>> GetMemberToUpdateAsync(int? id)
    {
        if (id == null || id.Value == 0)
            return Result<MemberUpdateViewModel?>.Fail("Id Not Found");

        var member = await _unitOfWork.GetRepository<Member>().GetByIdAsync(id.Value);

        if(member == null)
            return Result<MemberUpdateViewModel?>.Fail("Member Not Found");

        var model = _mapper.Map<MemberUpdateViewModel>(member);
        return Result<MemberUpdateViewModel?>.Ok(model);
    }

    public async Task<Result> UpdateMemberAsync(MemberUpdateViewModel model)
    {
        try
        {
            if (model == null) return Result.Fail("Model Not Found");

            var members = _unitOfWork.GetRepository<Member>().GetAll();

            bool IsNotUniquePhone = members.Any(x => x.Phone == model.Phone && x.Id != model.Id);
            bool IsNotUniqueEmail = members.Any(x => x.Email == model.Email && x.Id != model.Id);

            if (IsNotUniqueEmail)
                return Result.Fail("Email Already Exist");

            if (IsNotUniquePhone)
                return Result.Fail("Phone Already Exist");

            var member = await _unitOfWork.GetRepository<Member>().GetByIdAsync(model.Id);

            if (member == null) return Result.Fail("Member Not Found");

            var mappedMemebr = _mapper.Map(model, member);

            await _unitOfWork.GetRepository<Member>().UpdateAsync(mappedMemebr);

            var result = await _unitOfWork.SaveChangesAsync() > 0;
            return result ? Result.Ok() : Result.Fail("Member is not Updated");
        }
        catch
        {
            return Result.Fail("Internal Server Error");
        }
    }
}
