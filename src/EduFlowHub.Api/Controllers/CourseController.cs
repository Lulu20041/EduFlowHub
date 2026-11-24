using EduFlowHub.Application.Abstractions;
using EduFlowHub.Application.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EduFlowHub.Api.Controllers
{
    [Route("api/courses")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly ICourseService _courses;

        public CourseController(ICourseService courses) => _courses = courses;

        /// <summary>Список курсов с фильтрацией по категории и автору.</summary>
        /// <param name="category">DEVELOPMENT, DESIGN или MARKETING.</param>
        /// <param name="authorId">ID автора курса.</param>
        /// <param name="page">Номер страницы, начиная с 1.</param>
        /// <param name="pageSize">Размер страницы, максимум 100.</param>
        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll(
            [FromQuery] string? category,
            [FromQuery] int? authorId,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken ct = default)
        {
            var pageRequest = new PageRequest { Page = page, PageSize = pageSize };

            return Ok(await _courses.GetPagedAsync(category, authorId, pageRequest, ct));
        }

        /// <summary>Курс по ID.</summary>
        [HttpGet("{id:int}", Name = "GetCourseById")]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetById(int id, CancellationToken ct)
            => Ok(await _courses.GetByIdAsync(id, ct));

        /// <summary>Создание курса. Автор — текущий пользователь.</summary>
        [HttpPost]
        [Authorize(Roles = "ADMIN,TEACHER")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public async Task<IActionResult> Create(
            [FromBody] CreateCourseRequest request, CancellationToken ct)
        {
            var dto = await _courses.CreateAsync(request, ct);

            // CreatedAtAction("GetCourseById", ...) падал с
            // "No route matches the supplied values": имя маршрута
            // разрешается, но URL не строится. Явный путь надёжнее.
            return Created($"/api/courses/{dto.Id}", dto);
        }

        /// <summary>Редактирование курса. Admin или автор.</summary>
        [HttpPut("{id:int}")]
        [Authorize(Roles = "ADMIN,TEACHER")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Update(
            int id, [FromBody] UpdateCourseRequest request, CancellationToken ct)
            => Ok(await _courses.UpdateAsync(id, request, ct));

        /// <summary>Удаление курса вместе с материалами. Admin или автор.</summary>
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "ADMIN,TEACHER")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            await _courses.DeleteAsync(id, ct);
            return NoContent();
        }

        /// <summary>Запись студента на курс.</summary>
        [HttpPost("{id:int}/enroll/{userId:int}")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Enroll(int id, int userId, CancellationToken ct)
        {
            await _courses.EnrollAsync(id, userId, ct);
            return NoContent();
        }
    }
}
