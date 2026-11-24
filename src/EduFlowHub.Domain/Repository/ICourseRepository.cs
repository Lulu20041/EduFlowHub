using Domain.Model;
using EduFlowHub.Domain.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduFlowHub.Domain.Repository
{
    public interface ICourseRepository
    {
        Task<(List<Course> Items, int TotalCount)> GetPagedAsync(
            Category? category,
            int? authorId,
            int skip,
            int take,
            CancellationToken ct = default);

        Task<Course?> GetCourseAsync(int id, CancellationToken ct);

        Task<Course?> GetWithUsersAsync(int id, CancellationToken ct);

        Task AddAsync(Course course, CancellationToken ct = default);

        Task DeleteAsync(Course course, CancellationToken ct = default);

        Task SaveChangesAsync(CancellationToken ct = default);
    }
}
