using eCommerce.Core.DTO;
using FluentValidation;

namespace eCommerce.Core.Validators;

public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(request => request.Email)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Email format is invalid");

        RuleFor(request => request.Password)
            .NotEmpty().WithMessage("Password is required");

        RuleFor(request => request.PersonName)
            .NotEmpty().WithMessage("Person name is requred")
            .MaximumLength(50).WithMessage("Person name should not be larger than 50 characters");

        RuleFor(request => request.Gender)
            .NotEmpty().WithMessage("Gender is required")
            .IsInEnum().WithMessage("Gender is invalid");
    }
}
