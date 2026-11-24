using EduFlowHub.Domain.Model.User;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduFlowHub.Application.DTO
{
    public sealed record UserDTO
    (
        int UserId,
        string UserName,
        string Email,
        string Role
    );

    public sealed record RegisterRequest
    {
        public string UserName { get; init; } = string.Empty;

        public string Email { get; init; } = string.Empty;

        public string Password { get; init; } = string.Empty;

        public UserRole Role { get; init; } = UserRole.STUDENT;
    }

    public sealed record LoginRequest
    {
        public string Email { get; init; } = string.Empty;

        public string Password { get; init; } = string.Empty;
    }

    public sealed record AuthResponse(
        string Token,
        DateTime ExpiresAt,
        UserDTO User
        );

    public sealed record ChangePasswordRequest
    {
        public string CurrentPassword { get; init; } = string.Empty;

        public string NewPassword { get; init; } = string.Empty;
    }

    public sealed record CreateUserRequest
    {
        public string UserName { get; init; } = string.Empty;

        public string Email { get; init; } = string.Empty;

        public string Password { get; init; } = string.Empty;

        public UserRole Role { get; init; } = UserRole.STUDENT;
    }
}
