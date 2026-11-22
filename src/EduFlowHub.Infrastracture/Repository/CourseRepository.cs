using Domain.Model;
using EduFlowHub.Domain.Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduFlowHub.Infrastracture.Repository
{
    public class CourseRepository : ICourseRepository
    {
        private HubContext context;

        public CourseRepository(HubContext context)
        {
            this.context = context;
        }
        public async Task<Course> GetCourseAsync(int id, CancellationToken ct)
        {
            Course? course = await context.Courses.FindAsync(id);
            return course;
        }

        public async Task<IQueryable<Course>> GetCoursesAsync(CancellationToken ct)
        {
            throw new NotImplementedException();
        }
    }
}
