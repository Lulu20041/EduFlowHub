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
            builder.ToTable("materials");

            builder.HasKey(m => m.Id);
            builder.Property(m => m.Title).IsRequired().HasMaxLength(250);

            builder.Property(m => m.MaterialType)
                .HasConversion<string>() 
                .HasMaxLength(16)
                .IsRequired();

            builder.Property(m => m.OrderNumber).IsRequired();
            builder.Property(m => m.CreatedAt).IsRequired();

            builder.OwnsOne(m => m.File, file =>
            {
                file.Property(f => f.StorageKey)
                    .HasColumnName("StorageKey")
                    .HasMaxLength(512)
                    .IsRequired();

                file.Property(f => f.Name)
                    .HasColumnName("FileName")
                    .HasMaxLength(512)
                    .IsRequired();

                file.Property(f => f.SizeBytes)
                    .HasColumnName("SizeBytes")
                    .IsRequired();

                file.Ignore(f => f.Extension);

                file.HasIndex(f => f.StorageKey).HasDatabaseName("IX_Materials_StorageKey");
            });

            // Указываем навигацию явно: HasOne<Course>() без неё создаёт
            // ВТОРУЮ связь, игнорируя LessonMaterial.Course, и в таблице
            // появляется лишняя колонка CourseId1.
            builder.HasOne(m => m.Course)
                .WithMany(c => c.Materials)
                .HasForeignKey(m => m.CourseId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(m => new { m.CourseId, m.OrderNumber })
                .IsUnique()
                .HasDatabaseName("IX_Materials_Course_Order");  
        }
    }
}
