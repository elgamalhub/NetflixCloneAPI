using FluentValidation;
using Portal.Application.Features.Auth.Commands.UpdatePassword;

namespace Portal.Application.Features.Auth.Commands.UpdatePassword.validators;

public class UpdatePasswordCommandValidator : AbstractValidator<UpdatePasswordCommand>
{
    public UpdatePasswordCommandValidator()
    {

        RuleFor(x => x.CurrentPassword)
            .NotEmpty().WithMessage("Current password is required.");

        RuleFor(x => x.NewPassword)
            .NotEmpty().WithMessage("New password is required.")
            .MinimumLength(8).WithMessage("New password must be at least 8 characters long.")
            .Matches(@"[A-Z]+").WithMessage("New password must contain at least one uppercase letter.")
            .Matches(@"[a-z]+").WithMessage("New password must contain at least one lowercase letter.")
            .Matches(@"\d+").WithMessage("New password must contain at least one digit.")
            .Must((cmd, newPwd) => !string.Equals(newPwd, cmd.CurrentPassword, System.StringComparison.Ordinal))
                .WithMessage("New password must be different from current password.");
    }
}