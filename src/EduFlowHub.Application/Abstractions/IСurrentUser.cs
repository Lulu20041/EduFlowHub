using EduFlowHub.Domain.Model.User;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduFlowHub.Application.Abstractions
{
    public interface ICurrentUser
    {
        int? UserId { get; }

        UserRole? Role { get; }

        bool IsAuthenticated => UserId.HasValue && Role.HasValue;

        bool IsAdmin => Role == UserRole.ADMIN;
    }
}
