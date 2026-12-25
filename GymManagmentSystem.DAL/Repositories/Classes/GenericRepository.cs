using GymManagmentSystem.DAL.Data.Contexts;
using GymManagmentSystem.DAL.Models;
using GymManagmentSystem.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagmentSystem.DAL.Repositories.Classes;

internal class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity, new()
{
    protected readonly GymDbContext _dbContext;
    private readonly DbSet<TEntity> _set;

    public GenericRepository(GymDbContext dbContext)
    {
        _dbContext = dbContext;
        _set = _dbContext.Set<TEntity>();
    }
    public async Task AddAsync(TEntity entity)
    {
        await _set.AddAsync(entity);
    }

    public async Task<int> CountAsync(Expression<Func<TEntity, bool>>? condition = null)
    {
        return condition == null ? 
            await _set.AsNoTracking().CountAsync() : await _set.AsNoTracking().CountAsync(condition);
    }

    public async Task DeleteAsync(TEntity entity)
    {
        _set.Remove(entity);
    }

    public IQueryable<TEntity> GetAll(bool tracking = false)
    {
        return tracking ? _set : _set.AsNoTracking();
    }

    public async Task<TEntity?> GetByIdAsync(int id)
    {
        return await _set.FindAsync(id);
    }

    public async Task UpdateAsync(TEntity entity)
    {
        _set.Update(entity);
    }
}
