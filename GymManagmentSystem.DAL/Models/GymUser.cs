using GymManagmentSystem.DAL.Models.Enums;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace GymManagmentSystem.DAL.Models;

public abstract class GymUser : BaseEntity
{
    public string Name { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string Phone { get; set; } = default!;
    public DateOnly DateOfBirth { get; set; }
    public Gender Gender { get; set; }
    public Address Address { get; set; } = default!;
}

// Not Clean Code
[Owned]
public class Address
{
    public int BuildingNumber { get; set; }
    public string Street { get; set; } = default!;
    public string City { get; set; } = default!;
}
