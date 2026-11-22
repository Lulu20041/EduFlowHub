using EduFlowHub.Domain;
using EduFlowHub.Domain.Model;
using EduFlowHub.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Model
{
    public class LessonMaterial
    {
        public int Id { get; private set; }

        public int CourseId { get; private set; }

        public Course Course { get; private set; } = null!;

        public string Title { get; private set; } = string.Empty;

        public int OrderNumber { get; private set; } 

        public FileFormat MaterialType { get; private set; }

        public DateTime CreatedAt { get; private set; }

        public StoredFile File { get; private set; } = null!;

        private LessonMaterial() { }

        public LessonMaterial(int courseId, string title, int orderNumber, FileFormat materialType, StoredFile file)
        {

            if (string.IsNullOrWhiteSpace(title))
                throw new DomainException("Material title is required");

            if (title.Length > 250)
                throw new DomainException("Material title is too long");

            if (orderNumber <= 0)
                throw new DomainException("Order must be positive");

            if (!Enum.IsDefined(materialType))
                throw new DomainException("Unsupported file format");

            CourseId = courseId;
            Title = title;
            OrderNumber = orderNumber;
            MaterialType = materialType;
            File = file;
            CreatedAt = DateTime.UtcNow;

        }

        public void Rename(string newTitle)
        {
            if (!string.IsNullOrWhiteSpace(newTitle))
                throw new DomainException("Material title is required");

            Title = newTitle;
        }

        public void ChangeOrder(int newOrder)
        {
            if (newOrder <= 0)
                throw new DomainException("Order must be positive");

            OrderNumber = newOrder;
        }


    }
}
