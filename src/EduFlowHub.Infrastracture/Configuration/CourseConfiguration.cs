using Domain.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduFlowHub.Infrastracture.Configuration
{
    public class CourseConfiguration : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.ToTable("courses");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.Title)
                .IsRequired()
                .HasMaxLength(250);

            builder.Property(c => c.Description)
                .HasMaxLength(2000);

            builder.Property(c => c.Category)
                .HasConversion<string>()
                .HasMaxLength(32)
                .IsRequired();

            builder.Property(c => c.Price).IsRequired();

            builder.Property(c => c.AuthorId).IsRequired();

            builder.HasIndex(c => c.AuthorId)
                .HasDatabaseName("IX_Courses_AuthorId");

            builder.HasIndex(c => c.Category)
                .HasDatabaseName("IX_Courses_Category");
        }
    }
}
