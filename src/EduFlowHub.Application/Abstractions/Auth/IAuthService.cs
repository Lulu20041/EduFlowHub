using EduFlowHub.Application.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduFlowHub.Application.Abstractions.Auth
{
    public interface IAuthService
    {
        Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default);

        Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default);

        Task ChangePasswordAsync(ChangePasswordRequest request, CancellationToken ct = default);
    }
}
