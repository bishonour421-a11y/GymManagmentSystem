
using AutoMapper;
using AutoMapper.Execution;
using GymManagmentSystem.BLL.Common;
using GymManagmentSystem.BLL.Services.Analytics.Interfaces;
using GymManagmentSystem.BLL.Services.Trainers.Interfaces;
using GymManagmentSystem.BLL.Services.Trainers.ViewModels;
using GymManagmentSystem.DAL.Models;
using GymManagmentSystem.DAL.Repositories.Interfaces;

namespace GymManagmentSystem.BLL.Services.Trainers.Classes;

public class TrainerService : ITrainerService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IAnalyticsNotifier _analyticsNotifier;

    public TrainerService(IUnitOfWork unitOfWork, IMapper mapper, IAnalyticsNotifier analyticsNotifier)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _analyticsNotifier = analyticsNotifier;
    }
    public async Task<Result<IEnumerable<TrainerViewModel>>> GetTrainersAsync()
    {
        var trainers = _unitOfWork.GetRepository<Trainer>().GetAll();

        var mapped = _mapper.Map<IEnumerable<TrainerViewModel>>(trainers);

        return Result<IEnumerable<TrainerViewModel>>.Ok(mapped);
    }
    public async Task<Result> CreateTrainerAsync(CreateTrainerViewModel model)
    {
        try
        {
            var trainers = _unitOfWork.GetRepository<Trainer>().GetAll();

            bool IsNotUniquePhone = trainers.Any(x => x.Phone == model.Phone);
            bool IsNotUniqueEmail = trainers.Any(x => x.Email == model.Email);


            if (IsNotUniqueEmail)
                return Result.Fail("Email Already Exist");

            if (IsNotUniquePhone)
                return Result.Fail("Phone Already Exist");

            var trainer = _mapper.Map<Trainer>(model);

            await _unitOfWork.GetRepository<Trainer>().AddAsync(trainer);

            var result = await _unitOfWork.SaveChangesAsync() > 0;
            await _analyticsNotifier.NotifyAnalyticsChangedAsync();

            return result ? Result.Ok() : Result.Fail("Trainer is Not Added");
        }
        catch
        {
            return Result.Fail("Internal Server Error");
        }
    }

    public async Task<Result<TrainerDetailesViewModel?>> GetTrainerAsync(int? id)
    {
        if (id == null || id.Value == 0)
            return Result<TrainerDetailesViewModel?>.NotFound("Id Not Found");

        var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(id.Value);
        if(trainer == null)
            return Result<TrainerDetailesViewModel?>.NotFound("Trainer Not Found");

        var mapped = _mapper.Map<TrainerDetailesViewModel>(trainer);

        return Result<TrainerDetailesViewModel?>.Ok(mapped);
    }

    public async Task<Result<TrainerUpdateViewModel?>> GetTrainerToUpdateAsync(int? id)
    {
        if (id == null || id.Value == 0)
            return Result<TrainerUpdateViewModel?>.NotFound("Id Not Found");

        var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(id.Value);

        if (trainer == null)
            return Result<TrainerUpdateViewModel?>.NotFound("Trainer Not Found");

        var mapped = _mapper.Map<TrainerUpdateViewModel>(trainer);

        return Result<TrainerUpdateViewModel?>.Ok(mapped);
    }

    public async Task<Result> UpdateTrainerAsync(TrainerUpdateViewModel model)
    {
        try
        {
            if (model == null)
                return Result.NotFound("Model Not Found");

            var trainers = _unitOfWork.GetRepository<Trainer>().GetAll();

            bool IsNotUniquePhone = trainers.Any(x => x.Phone == model.Phone && x.Id != model.Id);
            bool IsNotUniqueEmail = trainers.Any(x => x.Email == model.Email && x.Id != model.Id);

            if (IsNotUniqueEmail)
                return Result.Fail("Email Already Exist");

            if (IsNotUniquePhone)
                return Result.Fail("Phone Already Exist");

            var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(model.Id);
            if (trainer == null)
                return Result.NotFound("Trainer Not Found");

            var mapped = _mapper.Map(model, trainer);

            await _unitOfWork.GetRepository<Trainer>().UpdateAsync(mapped);

            var result = await _unitOfWork.SaveChangesAsync() > 0;

            return result ? Result.Ok() : Result.Fail("Trainer is not Updated");
        }
        catch
        {
            return Result.Fail("Internal Server Error");
        }
    }

    public async Task<Result> DeleteTrainerAsync(int? id)
    {
        try
        {
            if (id == null || id.Value == 0)
                return Result.NotFound("Id Not Found");

            var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(id.Value);

            if (trainer == null)
                return Result.NotFound("Trainer Not Found");

            var sessionsCount = await _unitOfWork.GetRepository<Session>()
                                                 .CountAsync(s => s.TrainerId == id.Value && s.EndDate > DateTime.Now);

            if (sessionsCount > 0)
                return Result.Fail("Trainer has upcoming or ongoing sessions");

            await _unitOfWork.GetRepository<Trainer>().DeleteAsync(trainer);

            var result = await _unitOfWork.SaveChangesAsync() > 0;
            await _analyticsNotifier.NotifyAnalyticsChangedAsync();

            return result ? Result.Ok() : Result.Fail("Trainer is Not Deleted");
        }
        catch
        {
            return Result.Fail("Internal Server Error");
        }
    }
}
