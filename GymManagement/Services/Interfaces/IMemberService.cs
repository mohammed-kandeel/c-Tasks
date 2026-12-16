using GymManagement.ViewModels.Member;
namespace GymManagement.Services.Interfaces;

public interface IMemberService
{
    Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct);
    Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct);
    Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default);
    Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int memberId,  CancellationToken ct = default);
    Task<bool> UpdateDetailsMemberAsync(int memberId, UpdateMemberViewModel model, CancellationToken ct = default);
    Task<bool> RemoveMemberAsync(int memberId, CancellationToken ct = default);
    Task<string?> GetMemberPhotoAsync(int memberId, CancellationToken ct = default); 

}
