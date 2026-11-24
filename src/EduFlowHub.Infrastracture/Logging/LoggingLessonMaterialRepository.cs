using Domain.Model;
using EduFlowHub.Domain.Repository;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace EduFlowHub.Infrastracture.Logging
{
    public class LoggingLessonMaterialRepository : ILessonMaterialRepository
    {
        private readonly ILessonMaterialRepository _inner;
        private readonly ILogger<LoggingLessonMaterialRepository> _logger;

        public LoggingLessonMaterialRepository(
            ILessonMaterialRepository inner,
            ILogger<LoggingLessonMaterialRepository> logger)
        {
            _inner = inner;
            _logger = logger;
        }

        public async Task<List<LessonMaterial>> GetMaterialsAsync()
        {
            var sw = Stopwatch.StartNew();

            var result = await _inner.GetMaterialsAsync();

            _logger.LogDebug(
                "Materials listed: count={Count} elapsed={ElapsedMs}ms",
                result.Count, sw.ElapsedMilliseconds);

            return result;
        }

        public async Task<LessonMaterial?> GetMaterialAsync(int id, CancellationToken ct = default)
        {
            var sw = Stopwatch.StartNew();

            var result = await _inner.GetMaterialAsync(id, ct);

            _logger.LogInformation(
                "Material fetched: materialId={MaterialId} found={Found} elapsed={ElapsedMs}ms",
                id, result is not null, sw.ElapsedMilliseconds);

            return result;
        }

        public async Task<List<LessonMaterial>> GetByCourseAsync(int courseId, CancellationToken ct = default)
        {
            var result = await _inner.GetByCourseAsync(courseId, ct);

            _logger.LogDebug(
                "Materials by course: courseId={CourseId} count={Count}",
                courseId, result.Count);

            return result;
        }

        public async Task AddAsync(LessonMaterial material, CancellationToken ct = default)
        {
            await _inner.AddAsync(material, ct);

            _logger.LogInformation(
                "Material staged for insert: courseId={CourseId} " +
                "title={Title} sizeBytes={SizeBytes}",
                material.CourseId, material.Title, material.File.SizeBytes);
        }

        public async Task DeleteAsync(LessonMaterial material, CancellationToken ct = default)
        {
            await _inner.DeleteAsync(material, ct);

            _logger.LogInformation(
                "Material staged for delete: materialId={MaterialId} " +
                "storageKey={StorageKey}",
                material.Id, material.File.StorageKey);
        }
    }
}
