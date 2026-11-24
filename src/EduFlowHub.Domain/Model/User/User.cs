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

        private User() { }

        public User(string userName, string email, string hashedPassword, UserRole role)
        {
            if (string.IsNullOrWhiteSpace(userName))
                throw new DomainException("User name is required");

            if (userName.Length > 100)
                throw new DomainException("User name is too long");

            if (string.IsNullOrWhiteSpace(email))
                throw new DomainException("Email is required");

            if (email.Length > 255)
                throw new DomainException("Email is too long");

            if (string.IsNullOrWhiteSpace(hashedPassword))
                throw new DomainException("Password is required");

            if (!Enum.IsDefined(role))
                throw new DomainException("Unsupported role");

            UserName = userName;
            Email = email;
            Password = hashedPassword;
            Role = role;
        }

        public void ChangePassword(string newHashedPassword)
        {
            if (string.IsNullOrWhiteSpace(newHashedPassword))
                throw new DomainException("Password is required");

            Password = newHashedPassword;
        }
    }
}
