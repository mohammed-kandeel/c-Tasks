using GymManagement.Context;
using GymManagement.Entities;
using GymManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace GymManagement.Repositories.Classes;

public class planRepositiory /*(GymDbContext _dbContext) /* primary constractor  */ : IplanRepositiory
{
    //private readonly GymDbContext _dbContext = new GymDbContext();
    private readonly GymDbContext _dbContext;
    public planRepositiory(GymDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
    {
        return await _dbContext.Plans.AsNoTracking().ToListAsync(ct);
    }
    public async Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default)
    {
        //return await _dbContext.Plans.FindAsync(new object[] { id }, cancellationToken: ct);
        return await _dbContext.Plans.FindAsync([id], cancellationToken: ct);
    }

    public async Task<int> UpdateAsync(CancellationToken ct = default)
    {
        //_dbContext.Plans.Update(plan); // update all columes 
        try
        {
            return await _dbContext.SaveChangesAsync(ct); //change tracker

        }
        catch (DbUpdateException ex)
        {
            Console.WriteLine(ex);
            return 0;
        }
    }
}