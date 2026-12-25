
using GymManagmentSystem.DAL.Models;

namespace GymManagmentSystem.DAL.Repositories.Interfaces;

public interface IPlanRepository : IGenericRepository<Plan>
{
    public Task<IEnumerable<Plan>> GetAllWithMemberShipAsync(bool tracking = false);
}
