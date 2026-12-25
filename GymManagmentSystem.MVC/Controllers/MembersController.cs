using GymManagmentSystem.BLL.Services.Attachment.Interfaces;
using GymManagmentSystem.BLL.Services.Members.Interfaces;
using GymManagmentSystem.BLL.Services.Members.ViewModels;
using GymManagmentSystem.DAL.Models;
using GymManagmentSystem.MVC.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagmentSystem.PL.Controllers;

[Authorize(Roles = "SuperAdmin")]
public class MembersController : Controller
{
    private readonly IMemberService _memberService;
    private readonly IAttachmentService _attachmentService;
    public MembersController(IMemberService memberService, IAttachmentService attachmentService)
    {
        _memberService = memberService;
        _attachmentService = attachmentService;
    }
    public async Task<IActionResult> Index()
    {
        var result = _memberService.GetMembersAsync();

        if (result.success)
            return View(result.value);
        else
            return RedirectToAction(nameof(Index), "Home");
    }

    public async Task<IActionResult> Create()
    {
        return View();
    }
    [HttpPost]
    public async Task<IActionResult> CreateMember(CreateMemberViewModel model)
    {
        if (!ModelState.IsValid)
            return View(nameof(Create), model);

        var result = await _memberService.CreateMemberAsync(model);

        if (result.success)
        {
            TempData["SuccessMessage"] = "Member Created Successfully";
            return RedirectToAction(nameof(Index));
        }

        TempData["ErrorMessage"] = result.error;
        return View(nameof(Create), model);
    }
    public async Task<IActionResult> Picture(int id)
    {
        var result = await _memberService.GetMemberAsync(id);

        if (!result.success)
            return NotFound();

        var file = _attachmentService.GetFile(result.value.Photo, "MemberPhotos");

        if (file == null)
            return NotFound();

        return File(file.Value.stream, file.Value.contentType);
    }
    public async Task<IActionResult> Details(int? id)
    {
        var result = await _memberService.GetMemberAsync(id);

        if(!result.success)
        {
            TempData["ErrorMessage"] = result.error;
            return RedirectToAction(nameof(Index));
        }
        return View(result.value);
    }

    public async Task<IActionResult> HealthRecordDetails(int? id)
    {
        var result = await _memberService.GetMemberHealthRecordAsync(id);

        if (!result.success)
        {
            TempData["ErrorMessage"] = result.error;
            return RedirectToAction(nameof(Index));
        }
        return View(result.value);
    }

    public async Task<IActionResult> EditMember(int? id)
    {
        var result = await _memberService.GetMemberToUpdateAsync(id);

        if (!result.success)
        {
            TempData["ErrorMessage"] = result.error;
            return RedirectToAction(nameof(Index));
        }
        return View(result.value);
    }
    [HttpPost]
    public async Task<IActionResult> EditMember(MemberUpdateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _memberService.UpdateMemberAsync(model);

        if (result.success)
        {
            TempData["SuccessMessage"] = "Member Updated Succesfully";
            return RedirectToAction(nameof(Index));
        }

        TempData["ErrorMessage"] = result.error;
        return View(model);
    }
    public async Task<IActionResult> Delete(int? id)
    {
        return View(id);
    }
    [HttpPost]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    { 
        var result = await _memberService.DeleteMemberAsync(id);

        if (result.success)
        {
            TempData["SuccessMessage"] = "Member Deleted Successfully";
            return RedirectToAction(nameof(Index));
        }
        TempData["ErrorMessage"] = result.error;
        return View(id);
    }
}
