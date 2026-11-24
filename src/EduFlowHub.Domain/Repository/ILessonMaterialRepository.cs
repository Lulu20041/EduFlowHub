using Domain.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduFlowHub.Domain.Repository
{
    public interface ILessonMaterialRepository
    {
        Task<List<LessonMaterial>> GetMaterialsAsync();

        Task<LessonMaterial?> GetMaterialAsync(int id, CancellationToken ct = default);

        Task<List<LessonMaterial>> GetByCourseAsync(int courseId, CancellationToken ct = default);

        Task AddAsync(LessonMaterial material, CancellationToken ct = default);

        Task DeleteAsync(LessonMaterial material, CancellationToken ct = default);

    }
}
