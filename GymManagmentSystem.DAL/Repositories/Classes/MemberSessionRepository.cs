using GymManagmentSystem.DAL.Data.Contexts;
using GymManagmentSystem.DAL.Models;
using GymManagmentSystem.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystem.DAL.Repositories.Classes;

internal class MemberSessionRepository : GenericRepository<MemberSession>, IMemberSessionRepository
{
    public MemberSessionRepository(GymDbContext dbContext) : base(dbContext)
    {
    }
    public async Task<IEnumerable<MemberSession>> GetBookingsBySessionIdAsync(int sessionId)
    {
        var members = await _dbContext.MemberSessions.AsNoTracking()
                                               .Include(x => x.Member)
                                               .Where(x => x.SessionId == sessionId)
                                               .ToListAsync();
        return members;
    }
}
