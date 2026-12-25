
namespace GymManagmentSystem.DAL.Models;

public class Plan : BaseEntity
{
    public string Name { get; set; } = default!;
    public string Description { get; set; } = default!;
    public int DurationDays { get; set; }
    public decimal Price { get; set; }
    public bool IsActive { get; set; } // Soft-delete flag 

    #region RelationShip

    public ICollection<MemberShip> MemberShips { get; set; } = default!;


    #endregion
}
