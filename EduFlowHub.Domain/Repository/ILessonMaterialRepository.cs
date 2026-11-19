using Domain.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduFlowHub.Domain.Repository
{
    public interface ILessonMaterialRepository
    {
        List<LessonMaterial> GetMaterials();

        LessonMaterial GetMaterial(int id);
    }
}
