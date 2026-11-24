using System;
using System.Collections.Generic;
using System.Text;

namespace EduFlowHub.Application.Abstractions.Auth
{
    public interface IPasswordHasher
    {
        string Generate(string password);

        bool Verify(string  password, string hashedPassword);
    }
}
