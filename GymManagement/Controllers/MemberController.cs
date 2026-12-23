using GymManagement.Services.Interfaces;
using GymManagement.ViewModels.Member;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace GymManagement.Controllers;

[Authorize(Roles ="SuberAdmin")]
public class MemberController : Controller
{
    private readonly IMemberService _memberService;
    private readonly IAttachmentService _attachmentService;

    public MemberController(IMemberService memberService, IAttachmentService attachmentService)
    {
        _memberService = memberService;
        _attachmentService = attachmentService;
    }

    #region Index
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
        => View(await _memberService.GetAllMembersAsync(ct));
    #endregion

    #region Details
    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken ct)
    {
        var memberDetails = await _memberService.GetMemberDetailsAsync(id, ct);
        if (memberDetails is null)
        {
            TempData["ErrorMessage"] = "Member not found";
            return RedirectToAction(nameof(Index));
        }
        return View(memberDetails);
    }
    #endregion

    #region Create
    [HttpGet]
    public IActionResult Create() => View();


    [HttpPost]
    [AutoValidateAntiforgeryToken]
    public async Task<IActionResult> Create(CreateMemberViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return View(model);
        var result = await _memberService.CreateMemberAsync(model, ct);

        if (!result)
        {
            ModelState.AddModelError("", "A Member can not be created");
            return View(model);
        }

        TempData["SuccessMessage"] = "Member added successfully";
        return RedirectToAction(nameof(Index));
    }
    #endregion

    #region Edit
    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var member = await _memberService.GetMemberToUpdateAsync(id, ct);
        if (member is null)
        {
            TempData["ErrorMessage"] = "Member not found";
            return RedirectToAction(nameof(Index));
        }
        return View(member);
    }

    [HttpPost]
    [AutoValidateAntiforgeryToken]
    public async Task<IActionResult> Edit([FromRoute] int id, UpdateMemberViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await _memberService.UpdateDetailsMemberAsync(id, model, ct);

        if (!result)
        {
            ModelState.AddModelError("", "Member details can not be updated");
            return View(model);
        }

        TempData["SuccessMessage"] = "Member details updated successfully";
        return RedirectToAction(nameof(Index));
    }
    #endregion

    #region Delete
    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var member = await _memberService.GetMemberDetailsAsync(id, ct);
        if (member is null)
        {
            TempData["ErrorMessage"] = "Member not found";
            return RedirectToAction(nameof(Index));
        }
        return View(member);
    }

    [HttpPost]
    [ActionName("Delete")]
    [AutoValidateAntiforgeryToken]
    public async Task<IActionResult> DeleteConfirmed([FromRoute] int id, CancellationToken ct)
    {
        var result = await _memberService.RemoveMemberAsync(id, ct);
        if (result)
            TempData["SuccessMessage"] = "Member deleted successfully";
        else
            TempData["ErrorMessage"] = "Member can not be deleted. Either the member does not exist or the member has an active/upcoming membership.";
        return RedirectToAction(nameof(Index));

    }
    #endregion

    #region picture
    [HttpGet]
    public async Task<IActionResult> picture(int id, CancellationToken ct)
    {
        var photo = await _memberService.GetMemberPhotoAsync(id, ct);
        if (string.IsNullOrEmpty(photo)) return NotFound();

        var file = _attachmentService.GetFile(photo, "MemberPictures");
        if (file is null) return NotFound();

        return File(file.Value.stream, file.Value.contentType);
    }

    #endregion
}
