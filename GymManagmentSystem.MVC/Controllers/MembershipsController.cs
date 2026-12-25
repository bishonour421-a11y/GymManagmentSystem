using GymManagmentSystem.BLL.Services.MemberShips.ViewModels;
using GymManagmentSystem.BLL.Services.MemberShipService.Interfaces;
using GymManagmentSystem.MVC.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagmentSystem.PL.Controllers;

[Authorize]
public class MembershipsController : Controller
{
    private IMembershipService _membershipService;

    public MembershipsController(IMembershipService membershipService)
    {
        _membershipService = membershipService;
    }

    public async Task<IActionResult> Index()
    {
        var result = await _membershipService.GetAllActiveMemberShipsAsync();

        if(!result.success)
            return RedirectToAction(nameof(Index), "Home");

        return View(result.value);
    }

    public async Task<IActionResult> Create()
    {
        await LoadMembersAndPlansForSelectedList();
        return View();
    }
    [HttpPost]
    public async Task<IActionResult> Create(CreateMembershipViewModel model)
    {
        if(!ModelState.IsValid)
        {
            await LoadMembersAndPlansForSelectedList();
            return View(nameof(Create), model);
        }

        var result = await _membershipService.CreateMemberShipAsync(model);

        if(!result.success)
        {
            await LoadMembersAndPlansForSelectedList();
            ModelState.AddModelError(string.Empty, result.error);
            return View(nameof(Create), model);
        }
        TempData["SuccessMessage"] = "MemberShip Created Successfully";
        return RedirectToAction(nameof(Index));
    }

    #region Helper Methods 

    private async Task LoadMembersAndPlansForSelectedList()
    {
        var members = await _membershipService.GetMembersForDropDownAsync();
        ViewBag.Members = new SelectList(members.value, "Id", "Name");

        var plans = await _membershipService.GetPlansForDropDownAsync();
        ViewBag.Plans = new SelectList(plans.value, "Id", "Name");
    }

    #endregion
    [HttpPost]
    public async Task<IActionResult> Cancel(int? id)
    {
        var result = await _membershipService.DeleteMemberShipAsync(id);

        if (result.success)
            TempData["SuccessMessage"] = "Membership Cancelled Successfully";
        else
            TempData["ErrorMessage"] = result.error;

        return RedirectToAction(nameof(Index));
    }
}
