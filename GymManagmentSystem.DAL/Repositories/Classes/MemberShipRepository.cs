
using GymManagmentSystem.DAL.Data.Contexts;
using GymManagmentSystem.DAL.Models;
using GymManagmentSystem.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystem.DAL.Repositories.Classes;

internal class MemberShipRepository : GenericRepository<MemberShip>, IMemberShipRepository
{
    public MemberShipRepository(GymDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<IEnumerable<MemberShip>> GetActiveMemberShipsWithRelatedDataAsync(bool tracking = false)
    {
        var now = DateTime.Now;

        return tracking ? await _dbContext.MemberShips.Include(x => x.Member).Include(x => x.Plan).Where(x => x.EndDate > now && x.CreatedAt <= now).ToListAsync()
                        : await _dbContext.MemberShips.AsNoTracking().Include(x => x.Member).Include(x => x.Plan).Where(x => x.EndDate > now && x.CreatedAt <= now).ToListAsync();
    }
}
