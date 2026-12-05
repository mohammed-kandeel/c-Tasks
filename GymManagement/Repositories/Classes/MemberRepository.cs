using GymManagement.Context;
using GymManagement.Entities;
using GymManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
namespace GymManagement.Repositories.Classes;

public class MemberRepository : IMemberRepository
{
    private readonly GymDbContext _dbContext;

    public MemberRepository(GymDbContext gymDbContext)
    {
        _dbContext = gymDbContext;
    }

    public async Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default)
        => await _dbContext.Members.AsNoTracking().ToListAsync(ct);
    public async Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(int id, DateTime now, CancellationToken ct = default)
    {
        return await _dbContext.Members
                    .AsNoTracking()
                    .Include(m => m.MemberSubscriptions
                        .Where(ms => ms.EndDate > now)
                        .OrderBy(ms => ms.StartDate)
                        .Take(1)
                    )
                    .ThenInclude(ms => ms.Plan)
                    .FirstOrDefaultAsync(m => m.Id == id, ct);
        /*
            Complete flow :
            1] Find the member by id
            2] Load their subscriptions [Memberships] where enddate> now
            3] Sort subscriptions based on startDate
            4] Take only one subscription
            5] Load its related plan
            6] Retrun member
         */
    }
    public async Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct) =>
        await _dbContext.Members.AsNoTracking().AnyAsync(predicate, cancellationToken: ct);
    public async Task<int> AddAsync(Member entity, CancellationToken ct = default)
    {
        await _dbContext.Members.AddAsync(entity, ct);
        return await SaveAsync(ct);
    }
    public async Task<Member?> FirstOrDefaultAsync(Expression<Func<Member, bool>> predicate, bool tracking = false, CancellationToken ct = default)
    {
        return tracking ?
            await _dbContext.Members.AsNoTracking().FirstOrDefaultAsync(predicate, ct) :
            await _dbContext.Members.FirstOrDefaultAsync(predicate, ct);


    }
    public async Task<int> UpdateAsync(CancellationToken ct = default)
    {
        return await SaveAsync(ct);
    }
    private async Task<int> SaveAsync(CancellationToken ct)
    {
        try
        {
            return await _dbContext.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex)
        {
            Console.WriteLine($"{ex}");
            return 0;
        }
    }

    public Task<int> DeleteAsync(Member member, CancellationToken ct = default)
    {
        _dbContext.Members.Remove(member);
        return SaveAsync(ct);
    }
}
