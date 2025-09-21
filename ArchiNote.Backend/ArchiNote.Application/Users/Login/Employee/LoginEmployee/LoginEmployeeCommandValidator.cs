using FluentValidation;

namespace ArchiNote.Application.Users.Login.Employee.LoginEmployee;

public sealed class LoginEmployeeCommandValidator :  AbstractValidator<LoginEmployeeCommand>
{
    public LoginEmployeeCommandValidator()
    {
        RuleFor(command => command.Email)
            .NotEmpty()
            .WithMessage("Email address is required")
            .EmailAddress()
            .WithMessage("Please enter a valid email address");

        RuleFor(command => command.Password)
            .NotEmpty()
            .WithMessage("Password is required.");
    }
}