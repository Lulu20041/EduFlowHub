using EduFlowHub.Domain.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Model
{
    public class LessonMaterial
    {
        public int Id { get; private set; }

        public Course CourseId { get; private set; }

        public string Title { get; private set; } = string.Empty;

        public int OrderNumber { get; private set; } 

        public FileFormat MaterialType { get; private set; }

        public DateTime CreatedAt { get; private set; }

        public FileInfo? FileInfo { get; private set; }

        public LessonMaterial() { }



    }
}
