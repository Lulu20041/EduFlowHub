using Domain.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduFlowHub.Infrastracture
{
    public class HubContext : DbContext
    {
        public HubContext() { }

        public HubContext(DbContextOptions<HubContext> options) : base(options) { }

        public DbSet<Course> Courses { get; set; }

        public DbSet<LessonMaterial> Materials { get; set; } 
    }
}
