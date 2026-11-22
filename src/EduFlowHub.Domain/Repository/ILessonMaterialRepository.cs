using Domain.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduFlowHub.Domain.Repository
{
    public interface ILessonMaterialRepository
    {
        Task<List<LessonMaterial>> GetMaterialsAsync();

        LessonMaterial GetMaterialAsync(int id);

        Task AddAsync(LessonMaterial material);
    }
}
