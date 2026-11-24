using EduFlowHub.Application.Abstractions;
using EduFlowHub.Application.DTO;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace EduFlowHub.Application.Services.Logging
{
    /// <summary>
    /// Декоратор сервиса курсов. Логирует операции изменения и отказы
    /// по правам доступа — эти записи нужны при разборе инцидентов.
    /// </summary>
    public class LoggingCourseService : ICourseService
    {
        private readonly ICourseService _inner;
        private readonly ICurrentUser _currentUser;
        private readonly ILogger<LoggingCourseService> _logger;

        public LoggingCourseService(
            ICourseService inner,
            ICurrentUser currentUser,
            ILogger<LoggingCourseService> logger)
        {
            _inner = inner;
            _currentUser = currentUser;
            _logger = logger;
        }

        public async Task<PagedResult<CourseDTO>> GetPagedAsync(
            string? category, int? authorId, PageRequest page,
            CancellationToken ct = default)
        {
            var sw = Stopwatch.StartNew();

            var result = await _inner.GetPagedAsync(category, authorId, page, ct);

            _logger.LogDebug(
                "Courses listed: category={Category} authorId={AuthorId} " +
                "page={Page} returned={Returned} total={Total} elapsed={ElapsedMs}ms",
                category ?? "(any)", authorId, page.Page,
                result.Items.Count, result.TotalCount, sw.ElapsedMilliseconds);

            return result;
        }

        public async Task<CourseDTO> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var result = await _inner.GetByIdAsync(id, ct);

            _logger.LogDebug("Course fetched: courseId={CourseId}", id);

            return result;
        }

        public async Task<CourseDTO> CreateAsync(
            CreateCourseRequest request, CancellationToken ct = default)
        {
            var result = await _inner.CreateAsync(request, ct);

            _logger.LogInformation(
                "Course created: courseId={CourseId} authorId={AuthorId} " +
                "title={Title} price={Price}",
                result.Id, result.AuthorId, result.Title, result.Price);

            return result;
        }

        public async Task<CourseDTO> UpdateAsync(
            int id, UpdateCourseRequest request, CancellationToken ct = default)
        {
            try
            {
                var result = await _inner.UpdateAsync(id, request, ct);

                _logger.LogInformation(
                    "Course updated: courseId={CourseId} userId={UserId} role={Role}",
                    id, _currentUser.UserId, _currentUser.Role);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    "Course update denied: courseId={CourseId} userId={UserId} " +
                    "role={Role} reason={Reason}",
                    id, _currentUser.UserId, _currentUser.Role, ex.GetType().Name);

                throw;
            }
        }

        public async Task DeleteAsync(int id, CancellationToken ct = default)
        {
            await _inner.DeleteAsync(id, ct);

            _logger.LogInformation(
                "Course deleted: courseId={CourseId} userId={UserId} role={Role}",
                id, _currentUser.UserId, _currentUser.Role);
        }

        public async Task EnrollAsync(
            int courseId, int userId, CancellationToken ct = default)
        {
            await _inner.EnrollAsync(courseId, userId, ct);

            _logger.LogInformation(
                "User enrolled: courseId={CourseId} userId={UserId} " +
                "initiatedBy={InitiatedBy}",
                courseId, userId, _currentUser.UserId);
        }
    }
}
