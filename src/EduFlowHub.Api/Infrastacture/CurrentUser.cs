using EduFlowHub.Application.Abstractions;
using EduFlowHub.Domain.Model.User;
using System.Security.Claims;

namespace EduFlowHub.Api.Infrastacture
{
    /// <summary>
    /// Текущий пользователь из JWT-claims. Заполняется ASP.NET Core
    /// при валидации токена — отдельный middleware не нужен.
    ///
    /// Лежит в Api, а не в Infrastructure: работает с HttpContext,
    /// то есть относится к веб-слою.
    /// </summary>
    public class CurrentUser : ICurrentUser
    {
        private readonly IHttpContextAccessor _accessor;

        public CurrentUser(IHttpContextAccessor accessor) => _accessor = accessor;

        /// <summary>Claim "sub" из токена.</summary>
        public int? UserId
        {
            get
            {
                // JwtSecurityTokenHandler переименовывает "sub" в
                // ClaimTypes.NameIdentifier. Проверяем оба имени —
                // поведение отличается между версиями пакета.
                var raw = _accessor.HttpContext?.User
                    .FindFirst(ClaimTypes.NameIdentifier)?.Value
                    ?? _accessor.HttpContext?.User
                        .FindFirst("sub")?.Value;

                return int.TryParse(raw, out var id) ? id : null;
            }
        }

        public UserRole? Role
        {
            get
            {
                var raw = _accessor.HttpContext?.User
                    .FindFirst(ClaimTypes.Role)?.Value;

                return Enum.TryParse<UserRole>(raw, ignoreCase: true, out var role)
                    ? role
                    : null;
            }
        }

        public bool IsAuthenticated => UserId.HasValue && Role.HasValue;

        public bool IsAdmin => Role == UserRole.ADMIN;
    }
}
