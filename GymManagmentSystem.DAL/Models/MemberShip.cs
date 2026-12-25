
namespace GymManagmentSystem.DAL.Models;

public class MemberShip : BaseEntity
{
    #region RelationShip
    public Plan Plan { get; set; } = default!;
    public int PlanId { get; set; }
    public Member Member { get; set; } = default!;
    public int MemberId { get; set; }
    #endregion
    // StartDate => CreatedAt 
    public DateTime EndDate { get; set; }
    public string Status => IsActive ? "Active" : "Expired";
    public bool IsActive => EndDate > DateTime.Now && CreatedAt <= DateTime.Now;

}
