using EduFlowHub.Application.Abstractions;
using EduFlowHub.Application.Abstractions.Files;
using EduFlowHub.Application.DTO;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace EduFlowHub.Application.Services
{
    public class LoggingMaterialService : IMaterialService
    {
        private readonly IMaterialService _inner;
        private readonly ICurrentUser _currentUser;
        private readonly ILogger<LoggingMaterialService> _logger;

        public LoggingMaterialService(
            IMaterialService inner,
            ICurrentUser currentUser,
            ILogger<LoggingMaterialService> logger)
        {
            _inner = inner;
            _currentUser = currentUser;
            _logger = logger;
        }

        public async Task<MaterialDTO> UploadAsync(int courseId, string title, int orderNumber,
            IFileForm file, CancellationToken ct = default)
        {
            var sw = Stopwatch.StartNew();

            try
            {
                var result = await _inner.UploadAsync(
                    courseId, title, orderNumber, file, ct);

                _logger.LogInformation(
                    "Material uploaded: materialId={MaterialId} courseId={CourseId} " +
                    "userId={UserId} sizeBytes={SizeBytes} elapsed={ElapsedMs}ms",
                    result.Id, courseId, _currentUser.UserId,
                    result.sizeBytes, sw.ElapsedMilliseconds);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex,
                    "Material upload failed: courseId={CourseId} userId={UserId} " +
                    "role={Role} fileName={FileName} reason={Reason}",
                    courseId, _currentUser.UserId, _currentUser.Role,
                    file.FileName, ex.GetType().Name);
                throw;
            }
        }

        public async Task<(Stream content, string fileName, string contentType)>
            DownloadAsync(int materialId, CancellationToken ct = default)
        {
            var sw = Stopwatch.StartNew();

            try
            {
                var result = await _inner.DownloadAsync(materialId, ct);

                _logger.LogInformation(
                    "Material downloaded: materialId={MaterialId} userId={UserId} " +
                    "role={Role} elapsed={ElapsedMs}ms",
                    materialId, _currentUser.UserId, _currentUser.Role,
                    sw.ElapsedMilliseconds);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    "Material download denied: materialId={MaterialId} " +
                    "userId={UserId} role={Role} reason={Reason}",
                    materialId, _currentUser.UserId, _currentUser.Role,
                    ex.GetType().Name);

                throw;
            }
        }

        public async Task<Stream> ExportCourseByZipAsync(
            int courseId, CancellationToken ct = default)
        {
            var sw = Stopwatch.StartNew();

            var archive = await _inner.ExportCourseByZipAsync(courseId, ct);

            _logger.LogInformation(
                "Course exported as zip: courseId={CourseId} userId={UserId} " +
                "archiveBytes={ArchiveBytes} elapsed={ElapsedMs}ms",
                courseId, _currentUser.UserId, archive.Length,
                sw.ElapsedMilliseconds);

            return archive;
        }

        public async Task DeleteAsync(int materialId, CancellationToken ct = default)
        {
            await _inner.DeleteAsync(materialId, ct);

            _logger.LogInformation(
                "Material deleted: materialId={MaterialId} userId={UserId} role={Role}",
                materialId, _currentUser.UserId, _currentUser.Role);
        }

        public async Task<IReadOnlyList<MaterialDTO>> GetCourseMaterialsAsync(
            int courseId, CancellationToken ct = default)
        {
            var result = await _inner.GetCourseMaterialsAsync(courseId, ct);

            _logger.LogDebug(
                "Course materials listed: courseId={CourseId} count={Count}",
                courseId, result.Count);

            return result;
        }

        public async Task<MaterialDTO> GetCourseMaterialAsync(
            int courseId, int materialId, CancellationToken ct = default)
        {
            var result = await _inner.GetCourseMaterialAsync(courseId, materialId, ct);

            _logger.LogDebug(
                "Material metadata fetched: materialId={MaterialId} courseId={CourseId}",
                materialId, courseId);

            return result;
        }
    }
}
