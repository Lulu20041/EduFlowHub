using EduFlowHub.Domain.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduFlowHub.Application.DTO
{
    public sealed record CourseDTO
    (
        int Id,
        string Title,
        int AuthorId,
        string Description,
        string Category,
        double Price,
        int MaterialsCount
        );

    public sealed record CreateCourseRequest
    {
        public string Title { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public Category Category { get; init; }
        public double Price { get; init; }
    }

    public sealed record UpdateCourseRequest
    {
        public string Title { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public Category Category { get; init; }
        public double Price { get; init; }
    }
}
