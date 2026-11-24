using EduFlowHub.Application.Abstractions.Auth;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduFlowHub.Infrastracture
{
    public class PasswordHasher : IPasswordHasher
    {
        public string Generate(string password)
        {
            return BCrypt.Net.BCrypt.EnhancedHashPassword(password);
        }

        public bool Verify(string password, string hashedPassword)
        {
            return BCrypt.Net.BCrypt.EnhancedVerify(password, hashedPassword);
        }
    }
}
