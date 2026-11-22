using Domain.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduFlowHub.Domain.Repository
{
    public interface ICourseRepository
    {
        Task<IQueryable<Course>> GetCoursesAsync(CancellationToken ct);

        Task<Course?> GetCourseAsync(int id, CancellationToken ct);
    }
}
