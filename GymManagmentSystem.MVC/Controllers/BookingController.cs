using GymManagmentSystem.BLL.Services.MemerSessions.Interfaces;
using GymManagmentSystem.BLL.Services.MemerSessions.ViewModels;
using GymManagmentSystem.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagmentSystem.PL.Controllers;

[Authorize]
public class BookingController : Controller
{
    private readonly IMemberSessionService _memberSessionService;

    public BookingController(IMemberSessionService memberSessionService)
    {
        _memberSessionService = memberSessionService;
    }

    public async Task<IActionResult> Index()
    {
        var result = await _memberSessionService.GetAllSessionsAsync();

        if (result.success)
            return View(result.value);
        else
            return RedirectToAction(nameof(Index), "Home");
    }

    public async Task<IActionResult> GetMembersForUpcomingSession(int sessionId)
    {
        var result = await _memberSessionService.GetMembersForUpComingSessionByIdAsync(sessionId);

        if (!result.success)
            return RedirectToAction(nameof(Index));

        ViewBag.SessionId = sessionId;
        return View(result.value);
    }
    public async Task<IActionResult> GetMembersForOngoingSession(int sessionId)
    {
        var result = await _memberSessionService.GetMembersForOngoingSessionByIdAsync(sessionId);

        if (!result.success)
            return RedirectToAction(nameof(Index));

        return View(result.value);
    }
    public async Task<IActionResult> Create(int sessionId)
    {
        await LoadMembersForSelectedList(sessionId);
        return View();
    }
    [HttpPost]
    public async Task<IActionResult> Create(CreateBookingViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await LoadMembersForSelectedList(model.SessionId);
            return View(nameof(Create), model);
        }

        var result = await _memberSessionService.CreateBookingAsync(model);

        if (result.success)
        {
            TempData["SuccessMessage"] = "Booking Created Successfully";
            return RedirectToAction(nameof(GetMembersForUpcomingSession), new { sessionId = model.SessionId});
        }

        ModelState.AddModelError(string.Empty, result.error);
        await LoadMembersForSelectedList(model.SessionId);
        return View(nameof(Create), model);
    }

    #region Helper Methods 

    private async Task LoadMembersForSelectedList(int sessionId)
    {
        var members = await _memberSessionService.GetMembersForDropDownAsync(sessionId);
        ViewBag.Members = new SelectList(members.value, "Id", "Name");
        ViewBag.SessionId = sessionId;
    }

    #endregion

    [HttpPost]
    public async Task<IActionResult> Cancel(int memberId, int sessionId)
    {
        var result = await _memberSessionService.CancelBookingAsync(memberId, sessionId);

        if (result.success)
            TempData["SuccessMessage"] = "Booking Cancelled Successfully";
        else
            TempData["ErrorMessage"] = result.error;

        return RedirectToAction(nameof(GetMembersForUpcomingSession), new { sessionId = sessionId});
    }
    [HttpPost]
    public async Task<IActionResult> Attended(int memberId, int sessionId)
    {
        var result = await _memberSessionService.MarkAsAttendedAsync(memberId, sessionId);

        if (result.success)
            TempData["SuccessMessage"] = "Attendance Recorded";
        else
            TempData["ErrorMessage"] = result.error;

        return RedirectToAction(nameof(GetMembersForOngoingSession), new { sessionId = sessionId});
    }
}
