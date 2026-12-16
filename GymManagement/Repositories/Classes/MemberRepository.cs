using GymManagement.Context;
using GymManagement.Entities;
using GymManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace GymManagement.Repositories.Classes;

public class MemberRepository(GymDbContext gymDbContext) : GenericRepository<Member>(gymDbContext), IMemberRepository
{

    //public MemberRepository(GymDbContext gymDbContext) : base(gymDbContext)
    //{
    //}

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

    public async Task<string?> GetPhotoAsync(int memberId, CancellationToken ct = default)
    {
        return await _Set.AsNoTracking().Where(m => m.Id == memberId).Select(m => m.Photo).FirstOrDefaultAsync(ct);
    }
}