using EduFlowHub.Application.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduFlowHub.Application.Abstractions
{
    public interface IUserService
    {
        Task<IReadOnlyList<UserDTO>> GetAllAsync(CancellationToken ct = default);

        Task<UserDTO> GetByIdAsync(int userId, CancellationToken ct = default);

        Task<UserDTO> CreateAsync(CreateUserRequest request, CancellationToken ct = default);

        Task DeleteAsync(int userId, CancellationToken ct = default);

        Task<IReadOnlyList<int>> GetEnrolledCourseIdsAsync(int userId, CancellationToken ct = default);
    }
}
