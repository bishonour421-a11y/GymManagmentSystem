
using GymManagmentSystem.DAL.Models;
using System.Linq.Expressions;

namespace GymManagmentSystem.DAL.Repositories.Interfaces;

public interface IGenericRepository<TEntity> where TEntity : BaseEntity, new()
{
    public IQueryable<TEntity> GetAll(bool tracking = false);
    public Task<TEntity?> GetByIdAsync(int id);
    public Task AddAsync(TEntity entity);
    public Task DeleteAsync(TEntity entity);
    public Task UpdateAsync(TEntity entity);
    public Task<int> CountAsync(Expression<Func<TEntity, bool>>? condition = null);
}
