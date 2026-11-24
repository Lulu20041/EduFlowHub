using Domain.Model;
using EduFlowHub.Domain.Model.User;
using EduFlowHub.Domain.Repository;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace EduFlowHub.Infrastracture.Logging
{
    public class LoggingUserRepository : IUserRepository
    {
        private readonly IUserRepository _inner;
        private readonly ILogger<LoggingUserRepository> _logger;

        public LoggingUserRepository(IUserRepository inner, ILogger<LoggingUserRepository> logger)
        {
            _inner = inner;
            _logger = logger;
        }

        public async Task<User?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var result = await _inner.GetByIdAsync(id, ct);

            _logger.LogInformation(
                "User fetched: userId={UserId} found={Found} role={Role}",
                id, result is not null, result?.Role);

            return result;
        }

        public async Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
        {
            var result = await _inner.GetByEmailAsync(email, ct);

            _logger.LogInformation(
                "User looked up by email: email={MaskedEmail} found={Found}",
                email, result is not null);

            return result;
        }

        public Task<bool> EmailExistsAsync(string email, CancellationToken ct = default)
            => _inner.EmailExistsAsync(email, ct);

        public async Task<List<User>> GetAllAsync(CancellationToken ct = default)
        {
            var result = await _inner.GetAllAsync(ct);

            _logger.LogDebug("Users listed: count={Count}", result.Count);

            return result;
        }

        public async Task AddAsync(User user, CancellationToken ct = default)
        {
            await _inner.AddAsync(user, ct);

            _logger.LogInformation(
                "User created: userId={UserId} userName={UserName} role={Role}",
                user.UserId, user.UserName, user.Role);
        }

        public async Task DeleteAsync(User user, CancellationToken ct = default)
        {
            await _inner.DeleteAsync(user, ct);

            _logger.LogInformation(
                "User deleted: userId={UserId} role={Role}",
                user.UserId, user.Role);
        }

        public async Task SaveChangesAsync(CancellationToken ct = default)
        {
            var sw = Stopwatch.StartNew();

            await _inner.SaveChangesAsync(ct);

            _logger.LogDebug("User changes saved: elapsed={ElapsedMs}ms",
                sw.ElapsedMilliseconds);
        }

        public async Task<List<Course>> GetEnrolledCoursesAsync(
            int userId, CancellationToken ct = default)
        {
            var result = await _inner.GetEnrolledCoursesAsync(userId, ct);

            _logger.LogDebug(
                "Enrolled courses fetched: userId={UserId} count={Count}",
                userId, result.Count);

            return result;
        }
    }
}
