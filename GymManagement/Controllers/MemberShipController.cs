using GymManagement.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
namespace GymManagement.Controllers;

public class MemberShipController(IMemberShipService _memberShipService) : Controller
{

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct) 
        => View(await _memberShipService.GetAllMemberShipsAsync(ct));


}
