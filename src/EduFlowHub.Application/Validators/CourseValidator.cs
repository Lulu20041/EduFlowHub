using EduFlowHub.Application.DTO;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduFlowHub.Application.Validators
{
    public class CreateCourseRequestValidator : AbstractValidator<CreateCourseRequest>
    {
        public CreateCourseRequestValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Course title is required")
                .MaximumLength(250).WithMessage("Course title is too long (max 250)");

            RuleFor(x => x.Description)
                .MaximumLength(2000).WithMessage("Description is too long (max 2000)");

            RuleFor(x => x.Category)
                .IsInEnum().WithMessage("Unsupported category");

            RuleFor(x => x.Price)
                .GreaterThanOrEqualTo(0).WithMessage("Price cannot be less than 0");
        }
    }

    public class UpdateCourseRequestValidator : AbstractValidator<UpdateCourseRequest>
    {
        public UpdateCourseRequestValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Course title is required")
                .MaximumLength(250).WithMessage("Course title is too long (max 250)");

            RuleFor(x => x.Description)
                .MaximumLength(2000).WithMessage("Description is too long (max 2000)");

            RuleFor(x => x.Category)
                .IsInEnum().WithMessage("Unsupported category");

            RuleFor(x => x.Price)
                .GreaterThanOrEqualTo(0).WithMessage("Price cannot be less than 0");
        }
    }
}
