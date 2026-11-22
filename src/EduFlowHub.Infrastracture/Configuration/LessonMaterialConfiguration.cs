using Domain.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduFlowHub.Infrastracture.Configuration
{
    public class LessonMaterialConfiguration : IEntityTypeConfiguration<LessonMaterial>
    {
        public void Configure(EntityTypeBuilder<LessonMaterial> builder)
        {
            builder.HasKey(m => m.Id);
            builder.Property(m => m.Title).IsRequired().HasMaxLength(500);

            builder.HasOne<Course>()
                .WithMany()
                .HasForeignKey(m => m.CourseId)
                .IsRequired()
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
