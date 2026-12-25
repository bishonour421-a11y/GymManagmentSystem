using GymManagmentSystem.DAL.Models;

namespace GymManagmentSystem.DAL.Repositories.Interfaces;

public interface IMemberSessionRepository : IGenericRepository<MemberSession>
{
    Task<IEnumerable<MemberSession>> GetBookingsBySessionIdAsync(int sessionId); 
}
