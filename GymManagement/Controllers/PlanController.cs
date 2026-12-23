using GymManagement.Services.Interfaces;
using GymManagement.ViewModels.Plan;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace GymManagement.Controllers;

[Authorize]
public class PlanController : Controller
{
    //public GymManagementDbContext DbContext = new GymManagementDbContext();
    //private readonly IplanRepositiory _planRepositiory = new planRepositiory();//DI
    //private readonly IplanRepositiory _planRepositiory;
    //private readonly IMemberShipRepositiory _memberShipRepositiory;

    //public PlanController(   IplanRepositiory planRepositiory, IMemberShipRepositiory memberShipRepositiory)
    //{
    //    _planRepositiory = planRepositiory;
    //    _memberShipRepositiory = memberShipRepositiory;
    //}

    private readonly IPlanService _planService;
    public PlanController(IPlanService planService)
    {
        _planService = planService;
    }

    #region Index & IndexTest
    public IActionResult IndexTest()
    {
        return View(); //return view with same action name [Views/Plan/IndexTest. cshtml]
        //return View("ViewTEST");
        //return View(new Member() {});
        //return View("ViewTEST", new Member() { });
    }
    //public async Task<IActionResult> Index()
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        //var plans = await DbContext.Plans.ToListAsync();
        //return View(plans);

        //var plans = await _planRepositiory.GetAllAsync(ct);
        //var plansViewModels = plans.Select(p => new PlanViewModel()
        //{
        //    Id = p.Id,
        //    Description = p.Description,
        //    DurationDays = p.DurationDays,
        //    Name = p.Name,
        //    IsActive = p.IsActive,
        //    Price = p.Price
        //});
        return View(await _planService.GetAllPlansAsync(ct));
    }
    #endregion

    #region Edit [GET & POST]

    #region ViewData vs ViewBag vs TempData
    /*
    ViewData , ViewBag
    -- > Send extra data between controller and view
    -- > Both use the same storage
    -- > Both are avialable in the current HTTP request

    -- > Pass Controller -- > View
    -- > Pass View -- > Layout
    -- > Pass View -- > Partial view

    -- > ViewData -- > object -- > explicit casting
    -- > ViewBag -- > Dynamic -- > no explicit casting


    - TempData
    -- > Send extra data between different HTTP Req
    -- > Survive against the redirect

    TempData["Message"] = "Plan edited successfully";
    return RedirectToAction("Index");

    view : @TempData["Message"]

    TempData.Peek("Key) : Read without marking for delete
    TempData. Keep("Key"): Keep data for another request

    */
    #endregion
    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        // get plan 
        var plan = await _planService.GetPlanToUpdateAsync(id, ct);

        // check if plan is null or is not active  --> redirect to index 
        if (plan is null)
        {
            TempData["ErrorMessage"] = "This plan can not be edited 2222";
            return RedirectToAction(nameof(Index));
        }

        return View(plan);
    }


    [HttpPost]
    [ValidateAntiForgeryToken] // Action filter
    public async Task<IActionResult> Edit([FromRoute] int id, UpdatePlanViewModel updatedPlan, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return View(updatedPlan);


        var result = await _planService.UpdatePlanAsync(id, updatedPlan, ct);

        if (result)
        {
            TempData["SuccessMessage"] = "Plan updated successfully";
            return RedirectToAction(nameof(Index));
        }
        else
        {
            ModelState.AddModelError(string.Empty, "plan faild to update");
            return View(updatedPlan);
        }
    }


    #endregion

    #region Toggle status

    [HttpPost]
    public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct)
    {
        if (await _planService.ToggleStatusAsync(id, ct))
            TempData["SuccessMessage"] = "Plan Status Changed";
        else
            TempData["ErrorMessage"] = "Faild to Change plan status";

        return RedirectToAction(nameof(Index));
    }
    #endregion
}