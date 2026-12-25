
namespace GymManagmentSystem.DAL.Models;

public class MemberSession : BaseEntity
{
    #region RelationShip
    public Member Member { get; set; } = default!;
    public int MemberId { get; set; }
    public Session Session { get; set; } = default!;
    public int SessionId { get; set; } 
    #endregion


    public int BookingDays { get; set; }
    public bool IsAttended { get; set; }
}
