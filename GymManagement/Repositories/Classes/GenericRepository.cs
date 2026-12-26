using GymManagement.Context;
using GymManagement.Entities;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using GymManagement.Repositories.Interfaces;
namespace GymManagement.Repositories.Classes;

public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity
{
    //field
    protected readonly GymDbContext _dbContext;
    protected readonly DbSet<TEntity> _Set;
    
    //ctor
    public GenericRepository(GymDbContext dbContext)
    {
        _dbContext = dbContext;
        _Set = dbContext.Set<TEntity>();
    }

    //meths
    public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
    {
        return await _Set.AsNoTracking().ToListAsync(ct);
    }
    public Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        //return await _Set.FindAsync(id, ct);
        return _Set.FindAsync(id, ct).AsTask();
    }
    public async Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, bool tracking = false, CancellationToken ct = default)
    {
        IQueryable<TEntity> query = tracking ? _Set : _Set.AsNoTracking();
        return await query.FirstOrDefaultAsync(predicate, ct);
    }
    public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct)
    {
        return await _Set.AsNoTracking().AnyAsync(predicate, cancellationToken: ct);
    }
    
    public async Task<int> AddAsync(TEntity entity, CancellationToken ct = default)
    {
        _Set.Add(entity);
        return await _SaveAsync(ct);
    }
  
    public async Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default)
    {
        _Set.Remove(entity);
        return await _SaveAsync(ct);
    }
    
    public async Task<int> UpdateAsync(CancellationToken ct = default)
    {
        return await _SaveAsync(ct);
    }
    
    private async Task<int> _SaveAsync(CancellationToken ct)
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
    public async Task<int> CountAsync(Expression<Func<TEntity, bool>>? predicate = null, CancellationToken ct = default)
        => predicate is null ? await _Set.CountAsync(ct) : await _Set.CountAsync(predicate, ct);
}