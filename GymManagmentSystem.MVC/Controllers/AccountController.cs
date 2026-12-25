using GymManagmentSystem.BLL.Services.Account.ViewModels;
using GymManagmentSystem.DAL.Models;
using GymManagmentSystem.MVC.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GymManagmentSystem.PL.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly ILogger<AccountController> _logger;

    public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, ILogger<AccountController> logger)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _logger = logger;
    }

    public IActionResult Login()
    {
        return View();
    }
    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if(!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _userManager.FindByEmailAsync(model.Email);

        if(user == null)
        {
            ModelState.AddModelError("InvalidLogin", "Invalid Email");
            return View(model);
        }

        var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, true);

        if (result.Succeeded)
        {
            _logger.LogInformation("Login is Successfully");
            return RedirectToAction(nameof(HomeController.Index), "Home");
        }
        else if (result.IsLockedOut)
        {
            _logger.LogWarning("User is Locked Out");
            ModelState.AddModelError("InvalidLogin", "This Account is Locked");
            return View(model);
        }
        else
        {
            ModelState.AddModelError("InvalidLogin", "Invalid Password");
            return View(model);
        }
    }
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }

    public async Task<IActionResult> AccessDenied()
    {
        return View();
    }
}
