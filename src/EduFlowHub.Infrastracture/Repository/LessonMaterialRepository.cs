using Domain.Model;
using EduFlowHub.Domain.Repository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduFlowHub.Infrastracture.Repository
{
    public class LessonMaterialRepository : ILessonMaterialRepository
    {
        private readonly HubContext _context;

        public LessonMaterialRepository(HubContext context) => _context = context;

        public Task<List<LessonMaterial>> GetMaterialsAsync() => _context.Materials.AsNoTracking().ToListAsync();

        public async Task<LessonMaterial?> GetMaterialAsync(int id, CancellationToken ct = default)
        {
            return await _context.Materials
                    .Include(m => m.Course).ThenInclude(c => c.Users)
                    .FirstOrDefaultAsync(m => m.Id == id, ct);
        }

        public async Task<List<LessonMaterial>> GetByCourseAsync(int courseId, CancellationToken ct = default)
        {
            return await _context.Materials
                .AsNoTracking()
                .Where(m => m.CourseId == courseId)
                .OrderBy(m => m.OrderNumber)
                .ToListAsync(ct);
        }

        public async Task AddAsync(LessonMaterial material, CancellationToken ct = default)
        {
            await _context.Materials.AddAsync(material, ct);
            await _context.SaveChangesAsync(ct);
        }

        public async Task DeleteAsync(LessonMaterial material, CancellationToken ct = default)
        {
            _context.Materials.Remove(material);
            await _context.SaveChangesAsync(ct);
        }

    }
}
