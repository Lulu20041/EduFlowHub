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
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _usersRepo;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IJwtTokenGenerator _tokenGenerator;
        private readonly ICurrentUser _currentUser;
        private readonly IValidator<RegisterRequest> _registerValidator;
        private readonly IValidator<LoginRequest> _loginValidator;
        private readonly IValidator<ChangePasswordRequest> _changePasswordValidator;

        public AuthService(
            IUserRepository usersRepo,
            IPasswordHasher passwordHasher,
            IJwtTokenGenerator tokenGenerator,
            ICurrentUser currentUser,
            IValidator<RegisterRequest> registerValidator,
            IValidator<LoginRequest> loginValidator,
            IValidator<ChangePasswordRequest> changePasswordValidator)
        {
            _usersRepo = usersRepo;
            _passwordHasher = passwordHasher;
            _tokenGenerator = tokenGenerator;
            _currentUser = currentUser;
            _registerValidator = registerValidator;
            _loginValidator = loginValidator;
            _changePasswordValidator = changePasswordValidator;
        }

        public async Task<AuthResponse> RegisterAsync(
            RegisterRequest request, CancellationToken ct = default)
        {
            if (request is null)
                throw new ValidationException("Request body is missing or malformed");

            var validation = await _registerValidator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                throw new ValidationException(validation.Errors);

            var email = request.Email.Trim();

            if (await _usersRepo.EmailExistsAsync(email, ct))
                throw new ConflictException("A user with this email already exists");

            var hashedPassword = _passwordHasher.Generate(request.Password);

            var user = new User(request.UserName.Trim(), email, hashedPassword, request.Role);

            await _usersRepo.AddAsync(user, ct);

            return BuildAuthResponse(user);
        }

        public async Task<AuthResponse> LoginAsync(
            LoginRequest request, CancellationToken ct = default)
        {
            if (request is null)
                throw new ValidationException("Request body is missing or malformed");

            var validation = await _loginValidator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                throw new ValidationException(validation.Errors);

            var user = await _usersRepo.GetByEmailAsync(request.Email, ct);


            if (user is null || !_passwordHasher.Verify(request.Password, user.Password))
                throw new UnauthorizedException("Invalid email or password");

            return BuildAuthResponse(user);
        }

        public async Task ChangePasswordAsync(
            ChangePasswordRequest request, CancellationToken ct = default)
        {
            var validation = await _changePasswordValidator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                throw new ValidationException(validation.Errors);

            var userId = _currentUser.UserId
                ?? throw new UnauthorizedException();

            var user = await _usersRepo.GetByIdAsync(userId, ct)
                ?? throw new NotFoundException($"User {userId} was not found");

            if (!_passwordHasher.Verify(request.CurrentPassword, user.Password))
                throw new UnauthorizedException("Current password is incorrect");

            user.ChangePassword(_passwordHasher.Generate(request.NewPassword));

            await _usersRepo.SaveChangesAsync(ct);
        }

        private AuthResponse BuildAuthResponse(User user)
        {
            var token = _tokenGenerator.Generate(
                user.UserId, user.UserName, user.Role.ToString());

            return new AuthResponse(token, DateTime.UtcNow, ToDto(user));
        }

        private static UserDTO ToDto(User u) => new(
            u.UserId, u.UserName, u.Email, u.Role.ToString());
    }
}
