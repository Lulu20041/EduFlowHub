using EduFlowHub.Api.Infrastacture;
using EduFlowHub.Application.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EduFlowHub.Api.Controllers
{
    [Route("api/courses/{courseId:int}/materials")]
    [ApiController]
    public class LessonMaterialController : ControllerBase
    {
        private readonly IMaterialService _materials;

        public LessonMaterialController(IMaterialService materials) => _materials = materials;

        // POST api/courses/7/materials
        /// <summary>Загрузка файла к курсу. Admin или автор курса.</summary>
        [HttpPost]
        [Authorize(Roles = "ADMIN,TEACHER")]
        [RequestSizeLimit(41943040)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public async Task<IActionResult> Upload(
            int courseId,
            [FromForm] string title,
            [FromForm] int orderNumber,
            Microsoft.AspNetCore.Http.IFormFile file,
            CancellationToken ct)
        {
            var dto = await _materials.UploadAsync(
                courseId, title, orderNumber, new FileForm(file), ct);

            // Явный путь вместо CreatedAtAction: он падал с
            // "No route matches the supplied values".
            return Created(
                $"/api/courses/{courseId}/materials/{dto.Id}", dto);
        }

        // GET api/courses/7/materials
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll(int courseId, CancellationToken ct)
            => Ok(await _materials.GetCourseMaterialsAsync(courseId, ct));

        // GET api/courses/7/materials/3
        [HttpGet("{id:int}", Name = "GetMaterialById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetById(int courseId, int id, CancellationToken ct)
            => Ok(await _materials.GetCourseMaterialAsync(courseId, id, ct));

        // GET api/courses/7/materials/3/download
        /// <summary>
        /// Скачивание. Student — только записанные курсы,
        /// Teacher — только свои, Admin — всё.
        /// </summary>
        [HttpGet("{id:int}/download")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Download(int courseId, int id, CancellationToken ct)
        {
            var (content, fileName, contentType) = await _materials.DownloadAsync(id, ct);

            return File(content, contentType, fileName, enableRangeProcessing: true);
        }

        // GET api/courses/7/materials/export
        /// <summary>Все материалы курса одним zip. Admin и Teacher.</summary>
        [HttpGet("export")]
        [Authorize(Roles = "ADMIN,TEACHER")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> ExportZip(int courseId, CancellationToken ct)
        {
            var archive = await _materials.ExportCourseByZipAsync(courseId, ct);

            var stamp = DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");
            return File(archive, "application/zip", $"course-{courseId}-{stamp}.zip");
        }

        // DELETE api/courses/7/materials/3
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "ADMIN,TEACHER")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Delete(int courseId, int id, CancellationToken ct)
        {
            await _materials.DeleteAsync(id, ct);
            return NoContent();
        }
    }
}
