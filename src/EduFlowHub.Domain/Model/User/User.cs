using Domain.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduFlowHub.Domain.Model.User
{
    public class User
    {
        public int UserId { get; private set; }

        public string UserName { get; private set; } = string.Empty;

        public string Password { get; private set; } = string.Empty;

        public string Email { get; private set; } = string.Empty;

        public UserRole Role { get; private set; }

        public List<Course> Courses { get; private set; } = new();
    }
}
