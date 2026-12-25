
using FluentValidation;
using GymManagmentSystem.BLL.Services.Trainers.ViewModels;

namespace GymManagmentSystem.BLL.Validators.TrainerValidators;

public class TrainerUpdateViewModelValidator : AbstractValidator<TrainerUpdateViewModel>
{
    public TrainerUpdateViewModelValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email Is Required")
            .EmailAddress().WithMessage("Invalid email format");

        RuleFor(x => x.Phone)
            .NotEmpty().WithMessage("Phone Is Required")
            .Matches(@"^(010|011|012|015)\d{8}$").WithMessage("Phone number must be a valid Egyptian mobile number");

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

        RuleFor(x => x.Specialty)
            .IsInEnum().WithMessage("Specialty is required");
    }
}
