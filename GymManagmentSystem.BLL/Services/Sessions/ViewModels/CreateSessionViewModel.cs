
using System.ComponentModel.DataAnnotations;

namespace GymManagmentSystem.BLL.Services.Sessions.ViewModels;

public class CreateSessionViewModel
{
    [Display(Name = "Category")]
    public int CategoryId { get; set; }
    [Display(Name = "Trainer")]
    public int TrainerId { get; set; }
    public string Description { get; set; } = default!;
    public int Capacity { get; set; }
    [Display(Name = "Start Date & Time")]
    public DateTime StartDate { get; set; }
    [Display(Name = "End Date & Time")]
    public DateTime EndDate { get; set; }
}
