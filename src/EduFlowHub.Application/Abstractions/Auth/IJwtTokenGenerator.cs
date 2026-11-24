using System;
using System.Collections.Generic;
using System.Text;

namespace EduFlowHub.Application.Abstractions.Auth
{
    public interface IJwtTokenGenerator
    {
        string Generate(int userId, string userName, string role);
    }
}
