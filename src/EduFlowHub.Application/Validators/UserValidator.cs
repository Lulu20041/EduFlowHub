using EduFlowHub.Application.DTO;
using EduFlowHub.Domain.Model.User;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduFlowHub.Application.Validators
{
    public class UserValidator : AbstractValidator<RegisterRequest>
    {
        public UserValidator()
        {
            RuleFor(x => x.UserName)
                .NotEmpty().WithMessage("User name is required")
                .MaximumLength(100).WithMessage("User name is too long (max 100)");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Email format is invalid")
                .MaximumLength(255).WithMessage("Email is too long (max 255)");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required")
                .MaximumLength(100).WithMessage("Password is too long (max 100)");

            RuleFor(x => x.Role)
                .Must(role => role != UserRole.ADMIN)
                .WithMessage("Role ADMIN cannot be self-assigned. It can only be granted by an administrator.");
        }
    }

    public class LoginRequestValidator : AbstractValidator<LoginRequest>
    {
        public LoginRequestValidator()
        {
            RuleFor(x => x.Email).NotEmpty().WithMessage("Email is required");

            RuleFor(x => x.Password).NotEmpty().WithMessage("Password is required");
        }
    }

    public class ChangePasswordRequestValidator : AbstractValidator<ChangePasswordRequest>
    {
        public ChangePasswordRequestValidator()
        {
            RuleFor(x => x.CurrentPassword)
                .NotEmpty().WithMessage("Current password is required");

            RuleFor(x => x.NewPassword)
                .NotEmpty().WithMessage("New password is required")
                .MaximumLength(100).WithMessage("Password is too long (max 100)")
                .NotEqual(x => x.CurrentPassword)
                .WithMessage("New password must differ from the current one");
        }
    }

    public class CreateUserRequestValidator : AbstractValidator<CreateUserRequest>
    {
        public CreateUserRequestValidator()
        {
            RuleFor(x => x.UserName)
                .NotEmpty().WithMessage("User name is required")
                .MaximumLength(100).WithMessage("User name is too long (max 100)");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Email format is invalid")
                .MaximumLength(255).WithMessage("Email is too long (max 255)");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required");

            RuleFor(x => x.Role)
                .IsInEnum().WithMessage("Unsupported role");
        }
    }
}
