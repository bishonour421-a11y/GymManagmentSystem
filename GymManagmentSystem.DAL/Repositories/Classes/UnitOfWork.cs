
using GymManagmentSystem.DAL.Data.Contexts;
using GymManagmentSystem.DAL.Models;
using GymManagmentSystem.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystem.DAL.Repositories.Classes;

internal class UnitOfWork : IUnitOfWork
{
    private readonly GymDbContext _dbContext;
    public IMemberRepository memberRepository { get ; set ; }
    public ISessionRepository sessionRepository { get ; set ; }
    public IMemberShipRepository memberShipRepository { get; set; }
    public IMemberSessionRepository memberSessionRepository { get; set; }

    public UnitOfWork(GymDbContext dbContext,
        IMemberRepository memberRepository,
        ISessionRepository sessionRepository,
        IMemberShipRepository memberShipRepository,
        IMemberSessionRepository memberSessionRepository)
    {
        _dbContext = dbContext;
        this.memberRepository = memberRepository;
        this.sessionRepository = sessionRepository;
        this.memberShipRepository = memberShipRepository;
        this.memberSessionRepository = memberSessionRepository;
    }

    private readonly Dictionary<string, object> Repos = [];


    public IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity, new()
    {
        var type = typeof(TEntity).Name;

        if(!string.IsNullOrEmpty(type) && Repos.TryGetValue(type, out object value))
        {
            return (IGenericRepository<TEntity>)Repos[type];
        }

        var repo = new GenericRepository<TEntity>(_dbContext);

        Repos[type] = repo;
        return repo;
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _dbContext.SaveChangesAsync();
    }
}
