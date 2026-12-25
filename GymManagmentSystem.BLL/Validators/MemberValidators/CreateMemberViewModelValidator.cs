
using FluentValidation;
using System.ComponentModel.DataAnnotations;

namespace GymManagmentSystem.BLL.Validators.MemberValidators;

public class CreateMemberViewModelValidator : AbstractValidator<CreateMemberViewModel>
{
    public CreateMemberViewModelValidator()
    {
        RuleFor(x => x.PhotoFile)
            .NotNull().WithMessage("Photo File Is Required");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name Is Required")
            .Matches(@"^[a-zA-Z\s]+$").WithMessage("Name can only contain letters and spaces");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email Is Required")
            .EmailAddress().WithMessage("Invalid email format");

        RuleFor(x => x.Phone)
            .NotEmpty().WithMessage("Phone Is Required")
            .Matches(@"^(010|011|012|015)\d{8}$").WithMessage("Phone number must be a valid Egyptian mobile number");

        RuleFor(x => x.DateOfBirth)
            .NotEmpty().WithMessage("Date of Birth is required")
            .Must(d => d < DateOnly.FromDateTime(DateTime.Today))
            .WithMessage("Date of Birth must be in the past");

        RuleFor(x => x.Gender)
            .IsInEnum().WithMessage("Gender is required");

        RuleFor(x => x.BuildingNumber)
            .InclusiveBetween(1, 9000).WithMessage("Building Number must be between 1 and 9000");

        RuleFor(x => x.City)
            .NotEmpty().WithMessage("City Is Required")
            .Length(2, 100).WithMessage("City must be between 2 and 100 characters")
            .Matches(@"^[a-zA-Z\s]+$").WithMessage("City can only contain letters and spaces");

        RuleFor(x => x.Street)
            .NotEmpty().WithMessage("Street Is Required")
            .Length(2, 150).WithMessage("Street must be between 2 and 150 characters")
            .Matches(@"^[a-zA-Z0-9\s]+$").WithMessage("Street can only contain letters, numbers, and spaces");

        RuleFor(x => x.HealthRecordViewModel)
            .NotNull().WithMessage("Health record is required")
            .SetValidator(new HealthRecordViewModelValidator());
    }
}
