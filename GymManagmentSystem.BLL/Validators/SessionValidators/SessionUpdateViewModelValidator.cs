using FluentValidation;
using GymManagmentSystem.BLL.Services.Sessions.ViewModels;

namespace GymManagmentSystem.BLL.Validators.SessionValidators;

public class SessionUpdateViewModelValidator : AbstractValidator<SessionUpdateViewModel>
{
    public SessionUpdateViewModelValidator()
    {
        RuleFor(x => x.TrainerId)
            .GreaterThan(0).WithMessage("Trainer is Required");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is Required")
            .Length(10, 500).WithMessage("Description must be between 10 and 500 characters");

        RuleFor(x => x.StartDate)
            .NotEmpty().WithMessage("Start Date is Required")
            .Must(d => d > DateTime.Now).WithMessage("Start Date must be in the future");

        RuleFor(x => x.EndDate)
            .NotEmpty().WithMessage("End Date is Required")
            .GreaterThan(x => x.StartDate).WithMessage("End Date must be after Start Date");
    }
}
