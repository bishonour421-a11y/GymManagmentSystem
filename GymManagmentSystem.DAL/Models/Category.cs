
namespace GymManagmentSystem.DAL.Models;

public class Category : BaseEntity
{
    public string CategoryName { get; set; } = default!;

    #region RelationShip

    public ICollection<Session> Sessions { get; set; } = default!;


    #endregion
}
