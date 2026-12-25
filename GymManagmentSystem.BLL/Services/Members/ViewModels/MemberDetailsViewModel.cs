
namespace GymManagmentSystem.BLL.Services.Members.ViewModels;

public class MemberDetailsViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string Phone { get; set; } = default!;
    public string Gender { get; set; } = default!;
    public string? DateOfBirth { get; set; }
    public string? Photo { get; set; }
    public string? PlanName { get; set; }
    public string? MemberShipStartDate { get; set; }
    public string? MemberShipEndtDate { get; set; }
    public string Address { get; set; } = default!;
}
 