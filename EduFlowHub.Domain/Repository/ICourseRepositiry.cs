using Domain.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduFlowHub.Domain.Repository
{
    public interface ICourseRepositiry
    {
        List<Course> GetCourses();

        Course GetCourse(int id);
    }
}
