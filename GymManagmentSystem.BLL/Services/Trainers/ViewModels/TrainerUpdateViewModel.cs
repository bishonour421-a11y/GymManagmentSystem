
using GymManagmentSystem.DAL.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace GymManagmentSystem.BLL.Services.Trainers.ViewModels;

public class TrainerUpdateViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;

    [DataType(DataType.EmailAddress)]
    public string Email { get; set; } = default!;

    [DataType(DataType.PhoneNumber)]
    public string Phone { get; set; } = default!;
    public int BuildingNumber { get; set; }
    public string City { get; set; } = default!;
    public string Street { get; set; } = default!;
    public Specialty Specialty { get; set; } = default!;
}
