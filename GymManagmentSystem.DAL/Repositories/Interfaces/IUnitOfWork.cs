
using GymManagmentSystem.DAL.Models;

namespace GymManagmentSystem.DAL.Repositories.Interfaces;

public interface IUnitOfWork
{
    public IMemberRepository memberRepository { get; }
    public ISessionRepository sessionRepository { get; }
    public IMemberShipRepository memberShipRepository { get; }
    public IMemberSessionRepository memberSessionRepository { get; set; }
    public IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity, new();
    public Task<int> SaveChangesAsync();
}
