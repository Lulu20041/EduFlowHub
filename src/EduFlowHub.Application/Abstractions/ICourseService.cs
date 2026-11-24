using Domain.Model;
using EduFlowHub.Application.DTO;
using EduFlowHub.Domain.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduFlowHub.Application.Abstractions
{
    public interface ICourseService
    {
        public Task<PagedResult<CourseDTO>> GetPagedAsync(
    string? category, int? authorId, PageRequest page,
    CancellationToken ct = default);

        Task<CourseDTO> GetByIdAsync(int id, CancellationToken ct = default);

        Task<CourseDTO> CreateAsync(CreateCourseRequest request, CancellationToken ct = default);

        Task<CourseDTO> UpdateAsync(int id, UpdateCourseRequest request, CancellationToken ct = default);

        Task DeleteAsync(int id, CancellationToken ct = default);

        Task EnrollAsync(int courseId, int userId, CancellationToken ct = default);
    }
}
