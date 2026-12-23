using GymManagement.Services.Interfaces;
using GymManagement.ViewModels.Membership;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
namespace GymManagement.Controllers;

[Authorize]
public class MembershipController(IMembershipService _membershipService) : Controller
{

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
        => View(await _membershipService.GetAllMembershipsAsync(ct));

    [HttpGet]
    public async Task<IActionResult> Create(int? memberId, CancellationToken ct)
    {
        await PopulateDropDownAsync(ct);
        return View(new CreateMembershipViewModel { MemberId = memberId ?? 0, StartDate = DateTime.Now });
    }

    [HttpPost]
    [AutoValidateAntiforgeryToken]
    public async Task<IActionResult> Create(CreateMembershipViewModel model, CancellationToken ct)
    {
        if (ModelState.IsValid)
        {
            var result = await _membershipService.CreateMembershipAsync(model, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Membership created successfully";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", "Can not create the membership");
        }
        await PopulateDropDownAsync(ct);
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Cancel(int memberId,CancellationToken ct)
    {
        var result = await _membershipService.CancelMembershipAsync(memberId, ct);
        if(result)
                TempData["SuccessMessage"] = "Membership cancelled";
        else            
            TempData["ErrorMessage"] = "Can not cancel the membership";

        return RedirectToAction(nameof(Index)); 
    }

    //Loading data required for the plans and members dropdown
    private async Task PopulateDropDownAsync(CancellationToken ct)
    {
        ViewBag.Plans = new SelectList(await _membershipService.GetPlansForDropdownAsync(ct), "Id", "Name");
        ViewBag.Members = new SelectList(await _membershipService.GetMembersForDropdownAsync(ct), "Id", "Name");
    }
}
