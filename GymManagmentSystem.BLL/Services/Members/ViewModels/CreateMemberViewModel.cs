using GymManagmentSystem.BLL.Services.Members.ViewModels;
using GymManagmentSystem.DAL.Models.Enums;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

public class CreateMemberViewModel
{
    [Display(Name = "Profile Photo")]
    public IFormFile PhotoFile { get; set; } = default!;
    public string Name { get; set; } = default!;

    [DataType(DataType.EmailAddress)]
    public string Email { get; set; } = default!;

    [DataType(DataType.PhoneNumber)]
    public string Phone { get; set; } = default!;

    [DataType(DataType.Date)]
    public DateOnly DateOfBirth { get; set; }
    public Gender Gender { get; set; }
    public int BuildingNumber { get; set; }
    public string City { get; set; } = default!;
    public string Street { get; set; } = default!;
    public HealthRecordViewModel HealthRecordViewModel { get; set; } = default!;

}
