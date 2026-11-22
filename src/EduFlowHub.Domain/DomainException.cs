using System;
using System.Collections.Generic;
using System.Text;

namespace EduFlowHub.Domain
{
    public class DomainException : Exception
    {
        public DomainException(string message) : base(message)
        {

        }
    }
}
