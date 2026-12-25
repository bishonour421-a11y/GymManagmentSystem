using AutoMapper;
using GymManagmentSystem.BLL.Common;
using GymManagmentSystem.BLL.Services.Members.ViewModels;
using GymManagmentSystem.BLL.Services.MemberShips.ViewModels;
using GymManagmentSystem.BLL.Services.MemerSessions.Interfaces;
using GymManagmentSystem.BLL.Services.MemerSessions.ViewModels;
using GymManagmentSystem.BLL.Services.Sessions.ViewModels;
using GymManagmentSystem.DAL.Models;
using GymManagmentSystem.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystem.BLL.Services.MemberSessions.Classes;

internal class MemberSessionService : IMemberSessionService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public MemberSessionService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result> CreateBookingAsync(CreateBookingViewModel model)
    {
        try
        {
            var session = await _unitOfWork.sessionRepository.GetByIdAsync(model.SessionId);

            if (session == null)
                return Result.NotFound("Session Is Not Found");

            if (session.StartDate <= DateTime.Now)
                return Result.Fail("Session already started, can not be booked");

            var activeMemberShip = await _unitOfWork.memberShipRepository.GetAll()
                                                                            .Where(x => x.MemberId == model.MemberId && x.EndDate > DateTime.Now)
                                                                            .FirstOrDefaultAsync();
            if (activeMemberShip == null)
                return Result.Fail("Member does not have active membership");

            var isAlreadyBooked = await _unitOfWork.memberSessionRepository.GetAll()
                                                                           .Where(x => x.SessionId == model.SessionId && x.MemberId == model.MemberId)
                                                                           .FirstOrDefaultAsync();

            if (isAlreadyBooked != null)
                return Result.Fail("Session already booked");

            var countMembersInSession = await _unitOfWork.sessionRepository.GetCountBookedSlotsAsync(model.SessionId);

            if (countMembersInSession >= session.Capacity)
                return Result.Fail("Session is full");

            await _unitOfWork.memberSessionRepository.AddAsync(new MemberSession()
            {
                MemberId = model.MemberId,
                SessionId = session.Id,
                IsAttended = false,
                CreatedAt = DateTime.Now,
            });

            var result = await _unitOfWork.SaveChangesAsync() > 0;

            return result ? Result.Ok() : Result.Fail("MemberSession Not Added");
        }
        catch
        {
            return Result.Fail("Internal Server Error");
        }
    }

    public async Task<Result> CancelBookingAsync(int memberId, int sessionId)
    {
        try
        {
            var session = await _unitOfWork.sessionRepository.GetByIdAsync(sessionId);

            if (session == null)
                return Result.NotFound("Session Not Found");

            if (session.StartDate <= DateTime.Now)
                return Result.Fail("Can not cancel a booking for a session that already started");

            var booking = await _unitOfWork.memberSessionRepository.GetAll()
                                                                   .AsTracking()
                                                                   .Where(x => x.SessionId == sessionId && x.MemberId == memberId)
                                                                   .FirstOrDefaultAsync();
            if (booking == null)
                return Result.NotFound("Booking Not Found");

            await _unitOfWork.memberSessionRepository.DeleteAsync(booking);

            var result = await _unitOfWork.SaveChangesAsync() > 0;

            return result ? Result.Ok() : Result.Fail("Failed To Delete Booking");
        }
        catch
        {
            return Result.Fail("Internal Server Error");
        }
    }

    public async Task<Result<IEnumerable<SessionViewModel>>> GetAllSessionsAsync()
    {
        var sessions = await _unitOfWork.sessionRepository.GetAllSessionsWithTrainerAndCategory()
                                                    .Where(x => x.EndDate >= DateTime.Now)
                                                    .ToListAsync();

        var mappedSessions = _mapper.Map<IEnumerable<SessionViewModel>>(sessions);

        foreach (var session in mappedSessions)
        {
            session.AvailableSlots =
                session.Capacity - await _unitOfWork.sessionRepository.GetCountBookedSlotsAsync(session.Id);
            // n + 1 Problem
        }

        return Result<IEnumerable<SessionViewModel>>.Ok(mappedSessions);
    }

    public async Task<Result<IEnumerable<MemberSelectedViewModel>>> GetMembersForDropDownAsync(int sessionId)
    {
        var booked = _unitOfWork.memberSessionRepository.GetAll()
                                                        .Where(x => x.SessionId == sessionId);

        var bookedMembers = booked.Select(x => x.MemberId);

        var availableMembers = await _unitOfWork.memberRepository.GetAll()
                                                                 .Where(x => !bookedMembers.Contains(x.Id))
                                                                 .ToListAsync();

        var mapped = _mapper.Map<IEnumerable<MemberSelectedViewModel>>(availableMembers);

        return Result<IEnumerable<MemberSelectedViewModel>>.Ok(mapped);
    }

    public async Task<Result<IEnumerable<MemberForSessionViewModel>>> GetMembersForUpComingSessionByIdAsync(int sessionId)
    {
        var session = await _unitOfWork.sessionRepository.GetByIdAsync(sessionId);

        if (session == null)
            return Result<IEnumerable<MemberForSessionViewModel>>.NotFound("Session Not Found");

        var bookings = await _unitOfWork.memberSessionRepository.GetBookingsBySessionIdAsync(sessionId);

        var members = bookings.Select(s => new MemberForSessionViewModel
        {
            MemberId = s.MemberId,
            SessionId = s.SessionId,
            MemberName = s.Member.Name,
            BookingDate = s.CreatedAt.ToString("yyyy-MM-dd HH:mm"),
        }).ToList();

        return Result<IEnumerable<MemberForSessionViewModel>>.Ok(members);
    }
    public async Task<Result<IEnumerable<MemberForSessionViewModel>>> GetMembersForOngoingSessionByIdAsync(int sessionId)
    {
        var session = await _unitOfWork.sessionRepository.GetByIdAsync(sessionId);

        if (session == null)
            return Result<IEnumerable<MemberForSessionViewModel>>.NotFound("Session Not Found");

        var bookings = await _unitOfWork.memberSessionRepository.GetBookingsBySessionIdAsync(sessionId);

        var members = bookings.Select(s => new MemberForSessionViewModel
        {
            MemberId = s.MemberId,
            SessionId = s.SessionId,
            MemberName = s.Member.Name,
            BookingDate = s.CreatedAt.ToString("yyyy-MM-dd HH:mm"),
            IsAttended = s.IsAttended
        }).ToList();

        return Result<IEnumerable<MemberForSessionViewModel>>.Ok(members);
    }

    public async Task<Result> MarkAsAttendedAsync(int memberId, int sessionId)
    {
        var booked = await _unitOfWork.memberSessionRepository.GetAll()
                                                              .AsTracking()
                                                              .FirstOrDefaultAsync(x => x.MemberId == memberId && x.SessionId == sessionId);

        if (booked == null)
            return Result.NotFound("Booking Not Found");

        booked.IsAttended = true;
        booked.UpdatedAt = DateTime.Now;

        await _unitOfWork.memberSessionRepository.UpdateAsync(booked);

        var result = await _unitOfWork.SaveChangesAsync() > 0;

        return result ? Result.Ok() : Result.Fail("Failed To Mark As Attend");
    }
}
