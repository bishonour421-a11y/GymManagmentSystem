
using GymManagmentSystem.DAL.Models;

namespace GymManagmentSystem.DAL.Repositories.Interfaces;

public interface IMemberRepository : IGenericRepository<Member>
{
    public IQueryable<Member> GetMemberWithRelatedData(int id);
}
