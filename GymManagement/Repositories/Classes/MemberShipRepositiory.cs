using GymManagement.Context;
using GymManagement.Entities;
using GymManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
namespace GymManagement.Repositories.Classes;

public class MemberShipRepositiory(GymDbContext dbContext) : GenericRepository<MemberShip>(dbContext), IMemberShipRepositiory
{
    public async Task<List<MemberShip>> GetAllMemberShipsWithMemberAndPlanAsync(Expression<Func<MemberShip, bool>>? predicate = null, CancellationToken ct = default)
    {
        IQueryable<MemberShip> query = _dbContext.MemberShips
                 .AsNoTracking()
                 .Include(m => m.Member)
                 .Include(m => m.Plan);
        if (predicate is not null)
            query = query.Where(predicate);

        return await query.OrderBy(m => m.StartDate).ToListAsync(ct);
    }
    public async Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct)
    {
        //Get the latest end date of the membergs membership that have not ended
        //Return null if the member has no active or upcoming memberships
        return await _dbContext.MemberShips
            .Where(m => m.MemberId == memberId && m.EndDate > now)
            .MaxAsync(m=> (DateTime?)m.EndDate, ct);
    }
}

