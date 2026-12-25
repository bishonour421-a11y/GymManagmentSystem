
using GymManagmentSystem.DAL.Models;

namespace GymManagmentSystem.DAL.Repositories.Interfaces;

public interface ISessionRepository : IGenericRepository<Session>
{
    public IQueryable<Session> GetAllSessionsWithTrainerAndCategory();
    public Task<Session?> GetSessionWithTrainerAndCategory(int? id);
    public Task<int> GetCountBookedSlotsAsync(int sessionId);
}
