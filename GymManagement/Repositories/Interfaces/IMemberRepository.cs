using GymManagement.Entities;
using GymManagement.ViewModels.Member;
using System.Linq.Expressions;
namespace GymManagement.Repositories.Interfaces;

public interface IMemberRepository
{
    Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default);
    Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(int memberId, DateTime now, CancellationToken ct = default);
    Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct);
    Task<int> AddAsync(Member entity, CancellationToken ct = default);
    Task<Member?> FirstOrDefaultAsync(Expression<Func<Member, bool>> predicate, bool tracking = false, CancellationToken ct = default);
    Task<int> UpdateAsync(CancellationToken ct = default);
    Task<int> DeleteAsync(Member member, CancellationToken ct = default);
}

