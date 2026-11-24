using EduFlowHub.Application.Abstractions;
using EduFlowHub.Application.Abstractions.Auth;
using EduFlowHub.Application.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EduFlowHub.Api.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _auth;

        public AuthController(IAuthService auth) => _auth = auth;

        // POST api/auth/register
        /// <summary>
        /// Регистрация с выбором роли (STUDENT или TEACHER).
        /// Роль ADMIN недоступна — её выдаёт администратор.
        /// </summary>
        [HttpPost("register")]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public async Task<IActionResult> Register(
            [FromBody] RegisterRequest request, CancellationToken ct)
        {
            var result = await _auth.RegisterAsync(request, ct);

            // 201 без Location: отдельного GET /api/auth/{id} нет.
            // CreatedAtAction здесь не подходит — он требует маршрут.
            return StatusCode(StatusCodes.Status201Created, result);
        }

        // POST api/auth/login
        [HttpPost("login")]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Login(
            [FromBody] LoginRequest request, CancellationToken ct)
            => Ok(await _auth.LoginAsync(request, ct));

        // POST api/auth/change-password
        /// <summary>Смена собственного пароля.</summary>
        [HttpPost("change-password")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> ChangePassword(
            [FromBody] ChangePasswordRequest request, CancellationToken ct)
        {
            await _auth.ChangePasswordAsync(request, ct);
            return NoContent();
        }
    }
}
