
namespace GymManagmentSystem.BLL.Services.Plans.ViewModels;

public class PlanUpdateViewModel
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string Description { get; set; } = default!;
    public int DurationDays { get; set; }
    public decimal Price { get; set; }
}
