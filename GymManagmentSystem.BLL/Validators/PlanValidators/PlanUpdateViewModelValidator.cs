using FluentValidation;
using GymManagmentSystem.BLL.Services.Plans.ViewModels;

namespace GymManagmentSystem.BLL.Validators.PlanValidators;

public class PlanUpdateViewModelValidator : AbstractValidator<PlanUpdateViewModel>
{
    public PlanUpdateViewModelValidator()
    {
        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is Required");

        RuleFor(x => x.DurationDays)
            .GreaterThan(0).WithMessage("Duration Days is Required");

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("Price is Required");
    }
}
