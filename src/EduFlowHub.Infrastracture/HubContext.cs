using Domain.Model;
using EduFlowHub.Domain.Model.User;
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

        public DbSet<User> Users { get; set;  }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(HubContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }
    }
}
