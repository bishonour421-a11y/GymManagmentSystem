
using GymManagmentSystem.DAL.Models;

namespace GymManagmentSystem.DAL.Repositories.Interfaces;

public interface IMemberShipRepository : IGenericRepository<MemberShip>
{
    Task<IEnumerable<MemberShip>> GetActiveMemberShipsWithRelatedDataAsync(bool tracking = false);
}
