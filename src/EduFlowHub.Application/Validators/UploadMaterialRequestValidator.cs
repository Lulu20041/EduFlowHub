using EduFlowHub.Application.Abstractions.Files;
using EduFlowHub.Application.DTO;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduFlowHub.Application.Validators
{
    public class UploadMaterialRequestValidator : AbstractValidator<UploadMaterialRequest>
    {
        public const long MaxFileSize = 41943040L;

        public UploadMaterialRequestValidator()
        {
            RuleFor(f => f.Title)
                .NotEmpty()
                    .WithMessage("Material title is required")
                .MaximumLength(250)
                    .WithMessage("Material title is too long (max 250 characters)");

            RuleFor(f => f.OrderNumber)
                .NotEmpty()
                    .WithMessage("Order must be positive");

            RuleFor(f => f.FileName)
                .NotEmpty()
                    .WithMessage("File name is required")
                .Must(FileUploadValidator.IsAllowedExtension)
                .WithMessage(f =>
                    $"Format '{Path.GetExtension(f.FileName)}' is not supported. " +
                    $"Allowed: {FileUploadValidator.AllowedExtensionsToUse}");

            RuleFor(f => f.FileSize)
                .GreaterThan(0)
                    .WithMessage("File is empty")
                .LessThanOrEqualTo(FileUploadValidator.MaxFileSize)
                    .WithMessage(
                     $"File exceeds the limit of " +
                        $"{MaxFileSize / 1024 / 1024} MB");
        }
    }
}
