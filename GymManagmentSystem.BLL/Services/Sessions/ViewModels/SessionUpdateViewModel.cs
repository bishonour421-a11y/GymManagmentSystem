
using System.ComponentModel.DataAnnotations;

namespace GymManagmentSystem.BLL.Services.Sessions.ViewModels;

public class SessionUpdateViewModel
{
    [Display(Name = "Trainer")]
    public int TrainerId { get; set; }
    public string Description { get; set; } = default!;
    [Display(Name = "Start Date & Time")]
    public DateTime StartDate { get; set; }
    [Display(Name = "End Date & Time")]
    public DateTime EndDate { get; set; }
}
