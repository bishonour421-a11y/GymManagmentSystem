
using AutoMapper;
using GymManagmentSystem.BLL.Common;
using GymManagmentSystem.BLL.Services.Analytics.Interfaces;
using GymManagmentSystem.BLL.Services.Sessions.Interfaces;
using GymManagmentSystem.BLL.Services.Sessions.ViewModels;
using GymManagmentSystem.DAL.Models;
using GymManagmentSystem.DAL.Models.Enums;
using GymManagmentSystem.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystem.BLL.Services.Sessions.Classes;

public class SessionService : ISessionService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IAnalyticsNotifier _analyticsNotifier;
    public SessionService(IUnitOfWork unitOfWork, IMapper mapper, IAnalyticsNotifier analyticsNotifier)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _analyticsNotifier = analyticsNotifier;
    }
    public async Task<Result<IEnumerable<SessionViewModel>?>> GetAllSessionsAsync()
    {
        var sessions = _unitOfWork.sessionRepository.GetAllSessionsWithTrainerAndCategory();

        var mappedSessions = _mapper.Map<IEnumerable<SessionViewModel>>(sessions);

        foreach (var session in mappedSessions)
        {
            session.AvailableSlots =
                session.Capacity - await _unitOfWork.sessionRepository.GetCountBookedSlotsAsync(session.Id);
            // n + 1 Problem
        }

        return Result<IEnumerable<SessionViewModel>?>.Ok(mappedSessions);
    }
    public async Task<Result> CreateSessionAsync(CreateSessionViewModel model)
    {
        try
        {
            if (model.StartDate >= model.EndDate)
                return Result.Validation("Start Date must be Before End Date");

            if (model.StartDate <= DateTime.Now)
                return Result.Validation("Start Date must be in the Feture");

            if (model.Capacity < 1 && model.Capacity > 25)
                return Result.Validation("Capacity must be between 1 and 25");

            var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(model.TrainerId);

            if (trainer == null)
                return Result.NotFound("Trainer not Found");

            var category = await _unitOfWork.GetRepository<Category>().GetByIdAsync(model.CategoryId);

            if (category == null)
                return Result.NotFound("Category not Founf");

            var isValid = Enum.TryParse<Specialty>(category.CategoryName, true, out var categorySpecialty);
            if (!isValid || trainer.Specialty != categorySpecialty)
                return Result.Validation("Can not create this session because Trainer not match with Category");

            var session = _mapper.Map<Session>(model);

            await _unitOfWork.sessionRepository.AddAsync(session);

            var result = await _unitOfWork.SaveChangesAsync() > 0;
            await _analyticsNotifier.NotifyAnalyticsChangedAsync();

            return result ? Result.Ok() : Result.Fail("Session Not Added");
        }
        catch
        {
            return Result.Fail("Internal Server Error");
        }
    }

    public async Task<Result<IEnumerable<TrainerSelectedViewModel>>> GetTrainersForDropDownAsync()
    {
        var trainers = _unitOfWork.GetRepository<Trainer>().GetAll();

        if (!trainers.Any())
            return Result<IEnumerable<TrainerSelectedViewModel>>.Fail("Not Found any Trainers");

        var trainersMapped = _mapper.Map<IEnumerable<TrainerSelectedViewModel>>(trainers);

        return Result<IEnumerable<TrainerSelectedViewModel>>.Ok(trainersMapped);
    }

    public async Task<Result<IEnumerable<CategorySelectedViewModel>>> GetCategoriesForDropDownAsync()
    {
        var categories = _unitOfWork.GetRepository<Category>().GetAll();

        if (!categories.Any())
            return Result<IEnumerable<CategorySelectedViewModel>>.Fail("Not Found any Trainers");

        var categoriesMapped = _mapper.Map<IEnumerable<CategorySelectedViewModel>>(categories);

        return Result<IEnumerable<CategorySelectedViewModel>>.Ok(categoriesMapped);
    }

    public async Task<Result<SessionDetailsViewModel?>> GetSessionAsync(int? id)
    {
        if (id == null || id.Value == 0)
            return Result<SessionDetailsViewModel?>.NotFound("Id Not Found");

        var session = await _unitOfWork.sessionRepository.GetSessionWithTrainerAndCategory(id.Value);

        if(session == null)
            return Result<SessionDetailsViewModel?>.NotFound("Session Not Found");

        var mapped = _mapper.Map<SessionDetailsViewModel>(session);
        mapped.AvailableSlots = await _unitOfWork.sessionRepository.GetCountBookedSlotsAsync(session.Id);

        var result = _unitOfWork.GetRepository<Session>().GetByIdAsync(id.Value);
        return Result<SessionDetailsViewModel?>.Ok(mapped);
    }

    public async Task<Result<SessionUpdateViewModel?>> GetSessionToUpdateAsync(int? id)
    {
        if (id == null || id.Value == 0)
            return Result<SessionUpdateViewModel?>.NotFound("Id Is Not Found");

        var session = await _unitOfWork.sessionRepository.GetSessionWithTrainerAndCategory(id.Value);

        if(session == null)
            return Result<SessionUpdateViewModel?>.NotFound("Session Is Not Found");

        var CanUpdate = ValidateSessionIsEditable(session);

        if(!CanUpdate.success)
            return Result<SessionUpdateViewModel?>.Fail($"{CanUpdate.error}");

        var mapped = _mapper.Map<SessionUpdateViewModel>(session);

        return Result<SessionUpdateViewModel?>.Ok(mapped);
    }

    public async Task<Result> UpdateSessionAsync(int id, SessionUpdateViewModel model)
    {
        try
        {
            if (model == null)
                return Result.NotFound("Model Not Found");

            var session = await _unitOfWork.sessionRepository.GetSessionWithTrainerAndCategory(id);

            if (session == null)
                return Result.NotFound("Session Is Not Found");

            var CanUpdate = ValidateSessionIsEditable(session);

            if (!CanUpdate.success)
                return Result.Fail($"{CanUpdate.error}");

            var mapped = _mapper.Map(model, session);

            await _unitOfWork.sessionRepository.UpdateAsync(mapped);

            var result = await _unitOfWork.SaveChangesAsync() > 0;

            return result ? Result.Ok() : Result.Fail("Session Not Updated");
        }
        catch
        {
            return Result.Fail("Internal Server Error");
        }
    }

    public async Task<Result> DeleteSessionAsync(int? id)
    {
        if (id == null || id.Value == 0)
            return Result.NotFound("Id Is Not Found");

        var session = await _unitOfWork.sessionRepository.GetByIdAsync(id.Value);

        if (session == null)
            return Result.NotFound("Session Is Not Found");

        await _unitOfWork.sessionRepository.DeleteAsync(session);

        var result = await _unitOfWork.SaveChangesAsync() > 0;
        await _analyticsNotifier.NotifyAnalyticsChangedAsync();

        return result ? Result.Ok() : Result.Fail("Session Not Deleted");
    }


    #region Helper Method

    private static Result ValidateSessionIsEditable(Session session)
    {
        var dateNow = DateTime.Now;

        if (session.StartDate <= dateNow && session.EndDate >= dateNow)
            return Result.Fail("Can Not Updated Because This Session Is Ongoing");

        if (session.EndDate <= dateNow)
            return Result.Fail("Can Not Updated Because This Session Is Completed");


        return Result.Ok();
    }

   
    #endregion
}
