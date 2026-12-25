using GymManagmentSystem.BLL.Services.Sessions.Interfaces;
using GymManagmentSystem.BLL.Services.Sessions.ViewModels;
using GymManagmentSystem.MVC.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore.Migrations.Operations;

namespace GymManagmentSystem.PL.Controllers
{
    [Authorize]
    public class SessionsController : Controller
    {
        private readonly ISessionService _sessionService;

        public SessionsController(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }

        public async Task<IActionResult> Index()
        {
            var result = await _sessionService.GetAllSessionsAsync();

            if (result.success)
                return View(result.value);
            else
                return RedirectToAction(nameof(Index), "Home");
        }

        public async Task<IActionResult> Create()
        {
            await LoadTrainersAndCategoriesForSelectedList();

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateSession(CreateSessionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadTrainersAndCategoriesForSelectedList();
                return View(nameof(Create), model);
            }

            var result = await _sessionService.CreateSessionAsync(model);

            if(!result.success)
            {
                await LoadTrainersAndCategoriesForSelectedList();
                TempData["ErrorMessage"] = result.error;
                return View(nameof(Create), model);
            }

            TempData["SuccessMessage"] = "Session Created Successfully";
            return RedirectToAction(nameof(Index));
        }

        #region Helper Methods 

        private async Task LoadTrainersAndCategoriesForSelectedList()
        {
            var trainers = await _sessionService.GetTrainersForDropDownAsync();
            ViewBag.Trainers = new SelectList(trainers.value, "Id", "Name");

            var categories = await _sessionService.GetCategoriesForDropDownAsync();
            ViewBag.Categories = new SelectList(categories.value, "Id", "CategoryName");
        }

        #endregion

        public async Task<IActionResult> Details(int? id)
        {
            var result = await _sessionService.GetSessionAsync(id);

            if(!result.success)
            {
                await LoadTrainersAndCategoriesForSelectedList();
                TempData["ErrorMessage"] = result.error;
                return RedirectToAction(nameof(Index));
            }
            return View(result.value);
        }

        public async Task<IActionResult> Edit(int? id)
        {

            var result = await _sessionService.GetSessionToUpdateAsync(id);

            if(!result.success)
            {
                TempData["ErrorMessage"] = result.error;
                return RedirectToAction(nameof(Index));
            }

            await LoadTrainersAndCategoriesForSelectedList();
            return View(result.value);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, SessionUpdateViewModel model)
        {
            if(!ModelState.IsValid)
            {
                await LoadTrainersAndCategoriesForSelectedList();
                return View(nameof(Edit), model);
            }

            var result = await _sessionService.UpdateSessionAsync(id, model);

            if (!result.success)
            {
                await LoadTrainersAndCategoriesForSelectedList();

                TempData["ErrorMessage"] = result.error;
                return View(nameof(Edit), model);
            }
            TempData["SuccessMessage"] = "Session Updated Succesfully";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            return View(id);
        }
        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int? id)
        {
            var result = await _sessionService.DeleteSessionAsync(id);

            if (result.success)
            {
                TempData["SuccessMessage"] = "Session Deleted Successfully";
                return RedirectToAction(nameof(Index));
            }
            TempData["ErrorMessage"] = result.error;
            return View(id);
        }
    }
}
