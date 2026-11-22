using EduFlowHub.Application.Abstractions.Files;
using EduFlowHub.Application.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduFlowHub.Application.Abstractions
{
    public interface IMaterialService
    {
        Task<MaterialDTO> UploadAsync(int courseId, string title, int orderNumber, IFormFile file, CancellationToken ct = default);

        Task<(StreamContent content, string fileName, string contentType)> DownloadAsync(int materialId, CancellationToken ct = default);

        Task<Stream> ExportCourseByZipAsync(int courseId, CancellationToken ct = default);

        Task DeleteAsync(int materialId, CancellationToken ct = default);

        Task<IReadOnlyList<MaterialDTO>> GetCourseMaterialsAsync(int courseId, CancellationToken ct = default);

        Task<MaterialDTO> GetCourseMaterialAsync(int courseId, int materialId, CancellationToken ct = default);
    }
}
