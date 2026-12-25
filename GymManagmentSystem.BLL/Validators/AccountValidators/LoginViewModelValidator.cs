
using FluentValidation;
using GymManagmentSystem.BLL.Services.Account.ViewModels;

namespace GymManagmentSystem.BLL.Validators.AccountValidators;

public class LoginViewModelValidator : AbstractValidator<LoginViewModel>
{
    public LoginViewModelValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email Is Required");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password Is Required");
    }
}
