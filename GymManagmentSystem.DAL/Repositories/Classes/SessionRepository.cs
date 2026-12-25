
using GymManagmentSystem.DAL.Data.Contexts;
using GymManagmentSystem.DAL.Models;
using GymManagmentSystem.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystem.DAL.Repositories.Classes;

internal class SessionRepository : GenericRepository<Session>, ISessionRepository
{
    public SessionRepository(GymDbContext dbContext) : base(dbContext)
    {

    }
    public IQueryable<Session> GetAllSessionsWithTrainerAndCategory()
    {
        return _dbContext.Sessions.AsNoTracking().Include(x => x.Trainer).Include(x => x.Category);
    }
    public async Task<Session?> GetSessionWithTrainerAndCategory(int? id)
    {
        return await _dbContext.Sessions.AsNoTracking().Include(x => x.Trainer).Include(x => x.Category).FirstOrDefaultAsync();
    }
    public async Task<int> GetCountBookedSlotsAsync(int sessionId)
    {
        return await _dbContext.MemberSessions.AsNoTracking().Where(x => x.SessionId == sessionId).CountAsync();
    }
}
