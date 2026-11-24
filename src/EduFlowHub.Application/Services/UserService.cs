using EduFlowHub.Application.Abstractions;
using EduFlowHub.Application.Abstractions.Auth;
using EduFlowHub.Application.DTO;
using EduFlowHub.Domain.Model.User;
using EduFlowHub.Domain.Repository;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduFlowHub.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _usersRepo;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ICurrentUser _currentUser;
        private readonly IValidator<CreateUserRequest> _createValidator;

        public UserService(
            IUserRepository usersRepo,
            IPasswordHasher passwordHasher,
            ICurrentUser currentUser,
            IValidator<CreateUserRequest> createValidator)
        {
            _usersRepo = usersRepo;
            _passwordHasher = passwordHasher;
            _currentUser = currentUser;
            _createValidator = createValidator;
        }

        public async Task<IReadOnlyList<UserDTO>> GetAllAsync(CancellationToken ct = default)
        {
            EnsureAdmin();

            var users = await _usersRepo.GetAllAsync(ct);
            return users.Select(ToDto).ToList();
        }

        public async Task<UserDTO> GetByIdAsync(int userId, CancellationToken ct = default)
        {
            EnsureAdminOrSelf(userId);

            var user = await _usersRepo.GetByIdAsync(userId, ct)
                ?? throw new NotFoundException($"User {userId} was not found");

            return ToDto(user);
        }

        public async Task<UserDTO> CreateAsync(CreateUserRequest request, CancellationToken ct = default)
        {
            EnsureAdmin();

            var validation = await _createValidator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                throw new ValidationException(validation.Errors);

            var email = request.Email.Trim();

            if (await _usersRepo.EmailExistsAsync(email, ct))
                throw new ConflictException("A user with this email already exists");

            var hashedPassword = _passwordHasher.Generate(request.Password);

            var user = new User(request.UserName.Trim(), email, hashedPassword, request.Role);

            await _usersRepo.AddAsync(user, ct);

            return ToDto(user);
        }

        public async Task DeleteAsync(int userId, CancellationToken ct = default)
        {
            EnsureAdmin();

            if (userId == _currentUser.UserId)
                throw new ForbiddenException("You cannot delete your own account");

            var user = await _usersRepo.GetByIdAsync(userId, ct)
                ?? throw new NotFoundException($"User {userId} was not found");

            await _usersRepo.DeleteAsync(user, ct);
        }

        public async Task<IReadOnlyList<int>> GetEnrolledCourseIdsAsync(int userId, CancellationToken ct = default)
        {
            EnsureAdminOrSelf(userId);

            var courses = await _usersRepo.GetEnrolledCoursesAsync(userId, ct);
            return courses.Select(c => c.Id).ToList();
        }

        private void EnsureAdmin()
        {
            if (!_currentUser.IsAuthenticated)
                throw new UnauthorizedException();

            if (!_currentUser.IsAdmin)
                throw new ForbiddenException("This operation is available to administrators only");
        }

        private void EnsureAdminOrSelf(int userId)
        {
            if (!_currentUser.IsAuthenticated)
                throw new UnauthorizedException();

            if (_currentUser.IsAdmin || _currentUser.UserId == userId)
                return;

            throw new ForbiddenException("You can only access your own account");
        }

        private static UserDTO ToDto(User u) => new(
            u.UserId, u.UserName, u.Email, u.Role.ToString());
    }
}
