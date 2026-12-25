using GymManagmentSystem.BLL.Services.Plans.Interfaces;
using GymManagmentSystem.BLL.Services.Plans.ViewModels;
using GymManagmentSystem.DAL.Models;
using GymManagmentSystem.DAL.Repositories.Classes;
using GymManagmentSystem.DAL.Repositories.Interfaces;
using GymManagmentSystem.PL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace GymManagmentSystem.MVC.Controllers;

[Authorize]
public class PlansController : Controller
{
    private readonly IPlanService _planService;

    public PlansController(IPlanService planService)
    {
        _planService = planService;
    }
    public async Task<IActionResult> Index()
    {
        var result = await _planService.GetPlansAsync();

        if (result.success)
            return View(result.value);
        else
            return RedirectToAction(nameof(Index), "Home");

    }
    public async Task<IActionResult> Details(int id)
    {
        var result = await _planService.GetPlanAsync(id);

        if (!result.success)
        {
            TempData["ErrorMassage"] = result.error;
            return RedirectToAction(nameof(Index));
        }

        return View(result.value);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        var result = await _planService.GetPlanToUpdateAsync(id);

        if (!result.success)
        {
            TempData["ErrorMassage"] = result.error;
            return RedirectToAction(nameof(Index));
        }

        return View(result.value);
    }
    [HttpPost]
    public async Task<IActionResult> Edit(PlanUpdateViewModel model)
    {
        if(!ModelState.IsValid)
            return View(model);

        var result = await _planService.UpdatePlanAsync(model);

        if(result.success)
        {
            TempData["SuccessMessage"] = "Plan Updated Successfully";
            return RedirectToAction(nameof(Index));
        }
        TempData["ErrorMessage"] = result.error;
        return View(model);
    }
    [HttpPost]
    public async Task<IActionResult> Activate(int? id)
    {
        var result = await _planService.TogglePlanStatusAsync(id);

        if(result.success)
            TempData["SuccessMessage"] = "Plan status updated successfully";
        else
            TempData["ErrorMessage"] = result.error;
        return RedirectToAction(nameof(Index));
    }
}
