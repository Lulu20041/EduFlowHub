using EduFlowHub.Application.Abstractions;
using EduFlowHub.Application.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EduFlowHub.Api.Controllers
{
    [Route("api/users")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _users;

        public UsersController(IUserService userService) => _users = userService;

        // GET api/users  (только администратор)
        [HttpGet]
        [Authorize(Roles = "ADMIN")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll(CancellationToken ct)
            => Ok(await _users.GetAllAsync(ct));

        // GET api/users/5  (администратор или сам пользователь)
        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetById(int id, CancellationToken ct)
            => Ok(await _users.GetByIdAsync(id, ct));

        // POST api/users  (только администратор, может создать ADMIN)
        [HttpPost]
        [Authorize(Roles = "ADMIN")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public async Task<IActionResult> Create(
            [FromBody] CreateUserRequest request, CancellationToken ct)
        {
            var dto = await _users.CreateAsync(request, ct);
            return Created($"/api/users/{dto.UserId}", dto);
        }

        // DELETE api/users/5  (только администратор)
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "ADMIN")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            await _users.DeleteAsync(id, ct);
            return NoContent();
        }

        // GET api/users/5/courses
        [HttpGet("{id:int}/courses")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetEnrolledCourses(int id, CancellationToken ct)
            => Ok(await _users.GetEnrolledCourseIdsAsync(id, ct));
    }
}
