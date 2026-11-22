using System;
using System.Collections.Generic;
using System.Text;

namespace EduFlowHub.Application.DTO
{
    public sealed record MaterialDTO
    (
        int Id,
        int CourseId,
        string Title,
        int OrderNumber,
        string MaterialType,
        string FileName,
        long sizeBytes,
        DateTime CreatedAt
    );

    public sealed record UploadMaterialRequest
    {
        public string Title { get; init; } = string.Empty;

        public int OrderNumber { get; init; }

        public string FileName {  get; init; } = string.Empty;

        public long FileSize { get; init; }
    }
}
