
using System.ComponentModel.DataAnnotations;

namespace GymManagmentSystem.BLL.Services.Members.ViewModels;

public class MemberUpdateViewModel
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Photo { get; set; } 

    [DataType(DataType.EmailAddress)]
    public string Email { get; set; } = default!;

    [DataType(DataType.PhoneNumber)]
    public string Phone { get; set; } = default!;
    public int BuildingNumber { get; set; }
    public string City { get; set; } = default!;
    public string Street { get; set; } = default!;
}
