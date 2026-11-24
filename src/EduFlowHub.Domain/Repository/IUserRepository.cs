using Domain.Model;
using EduFlowHub.Domain.Model.User;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduFlowHub.Domain.Repository
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(int id, CancellationToken ct = default);

        Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);

        Task<bool> EmailExistsAsync(string email, CancellationToken ct = default);

        Task<List<User>> GetAllAsync(CancellationToken ct = default);

        Task AddAsync(User user, CancellationToken ct = default);

        Task DeleteAsync(User user, CancellationToken ct = default);

        Task SaveChangesAsync(CancellationToken ct = default);

        Task<List<Course>> GetEnrolledCoursesAsync(int userId, CancellationToken ct = default);
    }
}
