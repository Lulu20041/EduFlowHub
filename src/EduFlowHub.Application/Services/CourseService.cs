using Domain.Model;
using EduFlowHub.Application.Abstractions;
using EduFlowHub.Application.DTO;
using EduFlowHub.Domain.Model;
using EduFlowHub.Domain.Model.User;
using EduFlowHub.Domain.Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduFlowHub.Application.Services
{
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository _coursesRepo;
        private readonly IUserRepository _usersRepo;
        private readonly ICurrentUser _currentUser;

        public CourseService(ICourseRepository coursesRepo,
            IUserRepository usersRepo, ICurrentUser currentUser)
        {
            _coursesRepo = coursesRepo;
            _usersRepo = usersRepo;
            _currentUser = currentUser;
        }

        public async Task<PagedResult<CourseDTO>> GetPagedAsync(
    string? category, int? authorId, PageRequest page,
    CancellationToken ct = default)
        {

            Category? parsed = null;
            if (!string.IsNullOrWhiteSpace(category)
                && Enum.TryParse<Category>(category, ignoreCase: true, out var c))
                parsed = c;

            var (items, total) = await _coursesRepo.GetPagedAsync(
                parsed, authorId, page.Skip, page.PageSize, ct);

            return new PagedResult<CourseDTO>(
                items.Select(ToDto).ToList(),
                page.Page,
                page.PageSize,
                total);
        }

        public async Task<CourseDTO> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var course = await _coursesRepo.GetCourseAsync(id, ct)
                ?? throw new NotFoundException($"Course {id} was not found");

            return ToDto(course);
        }

        public async Task<CourseDTO> CreateAsync(
            CreateCourseRequest request, CancellationToken ct = default)
        {
            EnsureAuthenticated();

            var course = new Course(request.Title, _currentUser.UserId!.Value,
                request.Description, request.Category, request.Price);

            await _coursesRepo.AddAsync(course, ct);

            return ToDto(course);
        }

        public async Task<CourseDTO> UpdateAsync(
            int id, UpdateCourseRequest request, CancellationToken ct = default)
        {
            var course = await _coursesRepo.GetCourseAsync(id, ct)
                ?? throw new NotFoundException($"Course {id} was not found");

            EnsureCanEdit(course);

            course.Rename(request.Title);
            course.ChangeDescription(request.Description);
            course.ChangeCategory(request.Category);
            course.ChangePrice(request.Price);

            await _coursesRepo.SaveChangesAsync(ct);

            return ToDto(course);
        }

        public async Task DeleteAsync(int id, CancellationToken ct = default)
        {
            var course = await _coursesRepo.GetCourseAsync(id, ct)
                ?? throw new NotFoundException($"Course {id} was not found");

            EnsureCanEdit(course);

            await _coursesRepo.DeleteAsync(course, ct);
        }

        public async Task EnrollAsync(int courseId, int userId, CancellationToken ct = default)
        {
            EnsureAuthenticated();

            if (!_currentUser.IsAdmin && _currentUser.UserId != userId)
                throw new ForbiddenException("You can only enroll yourself");

            var course = await _coursesRepo.GetWithUsersAsync(courseId, ct)
                ?? throw new NotFoundException($"Course {courseId} was not found");

            var user = await _usersRepo.GetByIdAsync(userId, ct)
                ?? throw new NotFoundException($"User {userId} was not found");

            course.Enroll(user);

            await _coursesRepo.SaveChangesAsync(ct);
        }

        private void EnsureAuthenticated()
        {
            if (!_currentUser.IsAuthenticated)
                throw new UnauthorizedException();
        }

        private void EnsureCanEdit(Course course)
        {
            EnsureAuthenticated();

            if (_currentUser.IsAdmin) return;

            if (_currentUser.Role == UserRole.TEACHER
                && course.AuthorId == _currentUser.UserId) return;

            throw new ForbiddenException("You are not allowed to modify this course");
        }

        private static CourseDTO ToDto(Course c) => new(
            c.Id, c.Title, c.AuthorId, c.Description,
            c.Category.ToString(), c.Price, c.Materials.Count);
    }
}
