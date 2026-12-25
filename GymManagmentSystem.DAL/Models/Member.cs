
namespace GymManagmentSystem.DAL.Models;

public class Member : GymUser
{
    // JoinDate => CreatedAt
    public string? Photo { get; set; } = default!;

    #region RelationShip
    public HealthRecord HealthRecord { get; set; } = default!;
    public ICollection<MemberSession> MemberSessions { get; set; } = default!;
    public ICollection<MemberShip> MemberShips { get; set; } = default!;

    #endregion
}
