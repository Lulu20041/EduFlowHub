using FluentValidation.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduFlowHub.Application
{
    public abstract class AppException : Exception
    {
        protected AppException(string message) : base(message) { }

        public abstract int StatusCode { get; }
    }

    public sealed class UnauthorizedException : AppException
    {
        public UnauthorizedException(string message = "User is not authenticated")
            : base(message) { }

        public override int StatusCode => 401;
    }

    public sealed class ForbiddenException : AppException
    {
        public ForbiddenException(string message = "Access to this resource is forbidden")
            : base(message) { }

        public override int StatusCode => 403;
    }

    public sealed class NotFoundException : AppException
    {
        public NotFoundException(string message = "Resource not found") : base(message) { }

        public override int StatusCode => 404;
    }

    public sealed class FileMissingException : AppException
    {
        public FileMissingException(string message = "File content is no longer available")
            : base(message) { }

        public override int StatusCode => 410;
    }

    public sealed class UnsupportedFormatException : AppException
    {
        public UnsupportedFormatException(string message) : base(message) { }

        public override int StatusCode => 415;
    }

    public sealed class ConflictException : AppException
    {
        public ConflictException(string message) : base(message) { }

        public override int StatusCode => 409;
    }

    public sealed class ValidationException : AppException
    {
        public ValidationException(string message) : base(message)
            => Errors = new Dictionary<string, string[]>();

        public ValidationException(IEnumerable<ValidationFailure> failures)
            : base("One or more validation errors occurred")
        {

            Errors = failures
                .GroupBy(f => f.PropertyName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(f => f.ErrorMessage).ToArray());
        }

        public IDictionary<string, string[]> Errors { get; }

        public override int StatusCode => 400;
    }
}
