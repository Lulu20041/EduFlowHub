using EduFlowHub.Application;
using EduFlowHub.Domain;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

using AppValidationException = EduFlowHub.Application.ValidationException;
using FluentValidationException = FluentValidation.ValidationException;

namespace EduFlowHub.Api.Infrastacture
{
    public class AppExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<AppExceptionMiddleware> _logger;

        public AppExceptionMiddleware(
            RequestDelegate next,
            ILogger<AppExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (AppValidationException ex)
            {
                _logger.LogInformation(
                    "Validation failed: {Errors}", DescribeErrors(ex.Errors));

                await WriteProblemAsync(
                    context, ex.StatusCode, ex.Message, ex.Errors);
            }
            catch (FluentValidationException ex)
            {
                var errors = ex.Errors
                    .GroupBy(f => f.PropertyName)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(f => f.ErrorMessage).ToArray());

                _logger.LogInformation(
                    "Validation failed: {Errors}", DescribeErrors(errors));

                await WriteProblemAsync(
                    context, StatusCodes.Status400BadRequest,
                    "One or more validation errors occurred", errors);
            }
            catch (AppException ex)
            {
                _logger.LogInformation(
                    "Request rejected with {StatusCode}: {Message}",
                    ex.StatusCode, ex.Message);

                await WriteProblemAsync(context, ex.StatusCode, ex.Message);
            }
            catch (DomainException ex)
            {
                _logger.LogInformation("Domain rule violated: {Message}", ex.Message);
                await WriteProblemAsync(
                    context, StatusCodes.Status400BadRequest, ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception");

                // 5xx: детали наружу не отдаём — только в лог. Иначе
                // в ответ утекут строки подключения и структура БД.
                await WriteProblemAsync(
                    context, StatusCodes.Status500InternalServerError,
                    "An unexpected error occurred");
            }
        }

        private static async Task WriteProblemAsync(
            HttpContext context, int statusCode, string detail,
            IDictionary<string, string[]>? errors = null)
        {
            if (context.Response.HasStarted)
                return; 

            context.Response.Clear();
            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/problem+json";

            await context.Response.WriteAsJsonAsync(new ValidationProblemDetails(
                errors ?? new Dictionary<string, string[]>())
            {
                Status = statusCode,
                Title = ReasonPhrase(statusCode),
                Detail = detail,
                Instance = context.Request.Path,
            });
        }

        private static string DescribeErrors(IDictionary<string, string[]> errors)
            => string.Join("; ", errors.SelectMany(
                e => e.Value.Select(m => $"{e.Key}: {m}")));

        private static string ReasonPhrase(int statusCode) => statusCode switch
        {
            400 => "Bad Request",
            401 => "Unauthorized",
            403 => "Forbidden",
            404 => "Not Found",
            410 => "Gone",
            415 => "Unsupported Media Type",
            422 => "Unprocessable Entity",
            409 => "Conflict",
            _ => "Internal Server Error",
        };
    }
}
