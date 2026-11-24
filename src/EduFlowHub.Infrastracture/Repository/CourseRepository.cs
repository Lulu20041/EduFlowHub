using Domain.Model;
using EduFlowHub.Domain.Model;
using EduFlowHub.Domain.Repository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduFlowHub.Infrastracture.Repository
{
    public class CourseRepository : ICourseRepository
    {
        private HubContext _context;

        public CourseRepository(HubContext context)
        {
            _context = context;
        }
        public async Task<(List<Course> Items, int TotalCount)> GetPagedAsync(
           Category? category, int? authorId, int skip, int take,
           CancellationToken ct = default)
        {
            var query = _context.Courses
                .AsNoTracking()
                .Include(c => c.Materials)
                .AsQueryable();

            if (category.HasValue)
                query = query.Where(c => c.Category == category.Value);

            if (authorId.HasValue)
                query = query.Where(c => c.AuthorId == authorId.Value);

            var total = await query.CountAsync(ct);

            var items = await query
                .OrderBy(c => c.Id)
                .Skip(skip)
                .Take(take)
                .ToListAsync(ct);

            return (items, total);
        }

        public async Task<Course?> GetCourseAsync(int id, CancellationToken ct)
        {
            return await _context.Courses
                .Include(c => c.Users)
                .FirstOrDefaultAsync(c => c.Id == id, ct);
        }

        public async Task<Course?> GetWithUsersAsync(int id, CancellationToken ct)
        {
            return await _context.Courses
                .Include(c => c.Users)
                .Include(c => c.Materials)
                .FirstOrDefaultAsync(c => c.Id == id, ct);
        }

        public async Task AddAsync(Course course, CancellationToken ct = default)
        {
            await _context.Courses.AddAsync(course, ct);
            await _context.SaveChangesAsync(ct);
        }

        public async Task DeleteAsync(Course course, CancellationToken ct = default)
        {
            _context.Courses.Remove(course);
            await _context.SaveChangesAsync(ct);
        }

        public Task SaveChangesAsync(CancellationToken ct = default)
            => _context.SaveChangesAsync(ct);
    }
}
