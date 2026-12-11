using GymManagement.ViewModels.Membership;
namespace GymManagement.Services.Interfaces;

public interface IMembershipService
{
    Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct =default);
    Task<bool> CreateMembershipAsync(CreateMembershipViewModel model, CancellationToken ct = default);
    Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropdownAsync(CancellationToken ct = default);
    Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropdownAsync(CancellationToken ct = default);
    Task<bool> CancelMembershipAsync(int memberId, CancellationToken ct);
}
