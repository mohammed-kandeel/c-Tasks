using GymManagement.Entities;
using System.Linq.Expressions;
namespace GymManagement.Repositories.Interfaces;

public interface IMemberShipRepositiory : IGenericRepository<MemberShip>
{
    Task<List<MemberShip>> GetAllMemberShipsWithMemberAndPlanAsync(Expression<Func<MemberShip, bool>>? predicate = null, CancellationToken ct = default);
    Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct);
}
