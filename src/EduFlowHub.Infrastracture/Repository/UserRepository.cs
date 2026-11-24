using Domain.Model;
using EduFlowHub.Domain.Model.User;
using EduFlowHub.Domain.Repository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduFlowHub.Infrastracture.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly HubContext _context;

        public UserRepository(HubContext context) => _context = context;

        public async Task<User?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _context.Users
                .Include(u => u.Courses)
                .FirstOrDefaultAsync(u => u.UserId == id, ct);
        }

        public async Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
        {
            var normalized = email.Trim().ToLowerInvariant();

            return await _context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == normalized, ct);
        }

        public async Task<bool> EmailExistsAsync(string email, CancellationToken ct = default)
        {
            var normalized = email.Trim().ToLowerInvariant();

            return await _context.Users.AnyAsync(u => u.Email.ToLower() == normalized, ct);
        }

        public async Task<List<User>> GetAllAsync(CancellationToken ct = default)
        {
            return await _context.Users
                .AsNoTracking()
                .OrderBy(u => u.UserId)
                .ToListAsync(ct);
        }

        public async Task AddAsync(User user, CancellationToken ct = default)
        {
            await _context.Users.AddAsync(user, ct);
            await _context.SaveChangesAsync(ct);
        }

        public async Task DeleteAsync(User user, CancellationToken ct = default)
        {
            _context.Users.Remove(user);
            await _context.SaveChangesAsync(ct);
        }

        public async Task SaveChangesAsync(CancellationToken ct = default)
        {
            await _context.SaveChangesAsync(ct);
        }

        public async Task<List<Course>> GetEnrolledCoursesAsync(int userId, CancellationToken ct = default)
        {
            return await _context.Courses
                .AsNoTracking()
                .Where(c => c.Users.Any(u => u.UserId == userId))
                .ToListAsync(ct);
        }
    }
}
