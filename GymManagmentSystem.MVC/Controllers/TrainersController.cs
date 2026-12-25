using GymManagmentSystem.BLL.Services.Trainers.Interfaces;
using GymManagmentSystem.BLL.Services.Trainers.ViewModels;
using GymManagmentSystem.MVC.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagmentSystem.PL.Controllers;

[Authorize]
public class TrainersController : Controller
{
    private readonly ITrainerService _trainerService;

    public TrainersController(ITrainerService trainerService)
    {
        _trainerService = trainerService;
    }

    public async Task<IActionResult> Index()
    {
        var result = await _trainerService.GetTrainersAsync();

        if(result.success)
            return View(result.value);

        return RedirectToAction(nameof(Index), "Home");
    }

    public async Task<IActionResult> Create()
    {
        return View();
    }
    [HttpPost]
    public async Task<IActionResult> Create(CreateTrainerViewModel model)
    {
        if(!ModelState.IsValid)
            return View(model);

        var result = await _trainerService.CreateTrainerAsync(model);

        if(result.success)
        {
            TempData["SuccessMessage"] = "Trainer Created Successfully";
            return RedirectToAction(nameof(Index));
        }

        TempData["ErrorMessage"] = result.error;
        return View(nameof(Create), model);
    }
    public async Task<IActionResult> Details(int? id)
    {
        var result = await _trainerService.GetTrainerAsync(id);

        if(!result.success)
        {
            TempData["ErrorMessage"] = result.error;
            return RedirectToAction(nameof(Index));
        }
        return View(result.value);
    }
    public async Task<IActionResult> Edit(int? id)
    {
        var result = await _trainerService.GetTrainerToUpdateAsync(id);

        if(!result.success)
        {
            TempData["ErrorMessage"] = result.error;
            return RedirectToAction(nameof(Index));
        } 
        return View(result.value);
    }
    [HttpPost]
    public async Task<IActionResult> Edit(TrainerUpdateViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await _trainerService.UpdateTrainerAsync(model);

        if(!result.success)
        {
            TempData["ErrorMessage"] = result.error;
            return View(model);
        }

        TempData["SuccessMessage"] = "Trainer Updated Successfully";
        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Delete(int? id)
    {
        return View(id);
    }
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var result = await _trainerService.DeleteTrainerAsync(id);

        if (result.success)
        {
            TempData["SuccessMessage"] = "Trainer Deleted Successfully";
            return RedirectToAction(nameof(Index));
        }
        TempData["ErrorMessage"] = result.error;
        return View(id);
    }
}
