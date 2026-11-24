using Domain.Model;
using EduFlowHub.Domain.Model;
using EduFlowHub.Domain.Repository;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace EduFlowHub.Infrastracture.Logging
{
    public class LoggingCourseRepository : ICourseRepository
    {
        private readonly ICourseRepository _inner;
        private readonly ILogger<LoggingCourseRepository> _logger;

        public LoggingCourseRepository(
            ICourseRepository inner,
            ILogger<LoggingCourseRepository> logger)
        {
            _inner = inner;
            _logger = logger;
        }

        public async Task<(List<Course> Items, int TotalCount)> GetPagedAsync(
            Category? category,
            int? authorId,
            int skip,
            int take,
            CancellationToken ct = default)
        {
            var sw = Stopwatch.StartNew();

            var result = await _inner.GetPagedAsync(category, authorId, skip, take, ct);

            _logger.LogInformation(
                "Courses paged: category={Category} authorId={AuthorId} " +
                "skip={Skip} take={Take} returned={Returned} total={Total} " +
                "elapsed={ElapsedMs}ms",
                category?.ToString() ?? "(any)",
                authorId,
                skip,
                take,
                result.Items.Count,
                result.TotalCount,
                sw.ElapsedMilliseconds);

            return result;
        }

        public async Task<Course?> GetCourseAsync(int id, CancellationToken ct)
        {
            var sw = Stopwatch.StartNew();

            var result = await _inner.GetCourseAsync(id, ct);

            _logger.LogInformation(
                "Course fetched: courseId={CourseId} found={Found} " +
                "authorId={AuthorId} elapsed={ElapsedMs}ms",
                id, result is not null, result?.AuthorId, sw.ElapsedMilliseconds);

            return result;
        }

        public async Task<Course?> GetWithUsersAsync(int id, CancellationToken ct)
        {
            var sw = Stopwatch.StartNew();

            var result = await _inner.GetWithUsersAsync(id, ct);

            _logger.LogInformation(
                "Course with users fetched: courseId={CourseId} found={Found} " +
                "enrolledCount={EnrolledCount} elapsed={ElapsedMs}ms",
                id, result is not null, result?.Users.Count, sw.ElapsedMilliseconds);

            return result;
        }

        public async Task AddAsync(Course course, CancellationToken ct = default)
        {
            await _inner.AddAsync(course, ct);

            _logger.LogInformation(
                "Course created: courseId={CourseId} title={Title} " +
                "authorId={AuthorId} price={Price}",
                course.Id, course.Title, course.AuthorId, course.Price);
        }

        public async Task DeleteAsync(Course course, CancellationToken ct = default)
        {
            await _inner.DeleteAsync(course, ct);

            _logger.LogInformation(
                "Course deleted: courseId={CourseId} title={Title} authorId={AuthorId}",
                course.Id, course.Title, course.AuthorId);
        }

        public async Task SaveChangesAsync(CancellationToken ct = default)
        {
            var sw = Stopwatch.StartNew();

            await _inner.SaveChangesAsync(ct);

            _logger.LogDebug(
                "Course changes saved: elapsed={ElapsedMs}ms", sw.ElapsedMilliseconds);
        }
    }
}
