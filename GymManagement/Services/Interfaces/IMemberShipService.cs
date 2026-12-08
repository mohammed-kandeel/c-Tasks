using GymManagement.ViewModels.MemberShip;
namespace GymManagement.Services.Interfaces;

public interface IMemberShipService
{
    Task<IEnumerable<MemberShipViewModel>> GetAllMemberShipsAsync(CancellationToken ct =default);
    Task<bool> CreateMemberShipAsync(CreateMemberShipViewModel model, CancellationToken ct = default);
    Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropdownAsync(CancellationToken ct = default);
    Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropdownAsync(CancellationToken ct = default);
}
