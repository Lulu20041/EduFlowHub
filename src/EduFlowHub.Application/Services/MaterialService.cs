using Domain.Model;
using EduFlowHub.Application.Abstractions;
using EduFlowHub.Application.Abstractions.Files;
using EduFlowHub.Application.DTO;
using EduFlowHub.Application.Validators;
using EduFlowHub.Domain.Model.User;
using EduFlowHub.Domain.Repository;
using EduFlowHub.Domain.ValueObjects;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduFlowHub.Application.Services
{
    public class MaterialService : IMaterialService
    {
        private readonly ILessonMaterialRepository _materialsRepo;
        private readonly ICourseRepository _coursesRepo;
        private readonly IFileStorage _fileStorage;
        private readonly ICurrentUser _currentUser;
        private readonly IValidator<UploadMaterialRequest> _uploadValidator;

        public MaterialService(ILessonMaterialRepository materialsRepo,
            ICourseRepository coursesRepo,
            IFileStorage fileStorage,
            ICurrentUser currentUser,
            IValidator<UploadMaterialRequest> uploadValidator
            )
        {
            _materialsRepo = materialsRepo;
            _coursesRepo = coursesRepo;
            _fileStorage = fileStorage;
            _currentUser = currentUser;
            _uploadValidator = uploadValidator;
        }

        public async Task<MaterialDTO> UploadAsync(int courseId, string title, int orderNumber, IFormFile file, CancellationToken ct = default)
        {
            var request = new UploadMaterialRequest { Title = title, FileName = file.FileName, FileSize = file.Length, OrderNumber = orderNumber };

            var validation = await _uploadValidator.ValidateAsync(request, ct);

            if (!validation.IsValid)
                throw new ValidationException(validation.Errors);

            var course = await _coursesRepo.GetCourseAsync(courseId, ct)
                ?? throw new NotFoundException($"Course {courseId} was not found");

            EnsureCanWrite(course);

            var (format, extension) =
                FileUploadValidator.ValidateMetadata(file.FileName, file.Length);

            var folder = $"courses/{courseId}";

            await using var source = file.OpenReadStream();
            var storageKey = await _fileStorage.SaveAsync(source, extension, folder, ct);
            try
            {
                var storedFile = new StoredFile(storageKey,
                    Path.GetFileName(file.FileName),
                    file.Length);

                var material = new LessonMaterial(courseId, title, orderNumber, format, storedFile);

                await _materialsRepo.AddAsync(material);

                return ToDto(material);
            }
            catch
            {
                await _fileStorage.DeleteAsync(storageKey, ct);
                throw;
            }
        }

        public Task DeleteAsync(int materialId, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<(StreamContent content, string fileName, string contentType)> DownloadAsync(int materialId, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<Stream> ExportCourseByZipAsync(int courseId, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<MaterialDTO> GetCourseMaterialAsync(int courseId, int materialId, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<IReadOnlyList<MaterialDTO>> GetCourseMaterialsAsync(int courseId, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        private void EnsureCanWrite(Course course)
        {
            if (!_currentUser.IsAuthenticated)
                throw new UnauthorizedException();

            if (_currentUser.IsAdmin)
                return;

            if (_currentUser.Role == UserRole.TEACHER
                && course.AuthorId == _currentUser.UserId)
                return;

            throw new ForbiddenException("You are not allowed to modify this course");
        }

        private async Task EnsureCanReadAsync(LessonMaterial material, CancellationToken ct)
        {
            var course = material.Course
                ?? await _coursesRepo.GetCourseAsync(material.CourseId, ct)
                ?? throw new NotFoundException($"Course {material.CourseId} was not found");

            await EnsureCanReadCourseAsync(course, ct);
        }

        private Task EnsureCanReadCourseAsync(Course course, CancellationToken ct)
        {
            if (!_currentUser.IsAuthenticated)
                throw new UnauthorizedException();

            if (_currentUser.IsAdmin)
                return Task.CompletedTask;

            if (_currentUser.Role == UserRole.TEACHER
                && course.AuthorId == _currentUser.UserId)
                return Task.CompletedTask;

            if (_currentUser.Role == UserRole.STUDENT
                && course.Users.Any(u => u.UserId == _currentUser.UserId))
                return Task.CompletedTask;

            throw new ForbiddenException("You do not have access to this material");
        }

        private static MaterialDTO ToDto(LessonMaterial m) => new(m.Id, m.CourseId, m.Title, m.OrderNumber,
            m.MaterialType.ToString(), m.File.Name, m.File.SizeBytes, m.CreatedAt);
    }
}
