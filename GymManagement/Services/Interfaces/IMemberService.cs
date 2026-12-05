using GymManagement.ViewModels.Member;
namespace GymManagement.Services.Interfaces;

public interface IMemberService
{
    Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct);
    Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct);
    Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default);

}
