using System;
using System.Collections.Generic;
using System.Text;

namespace EduFlowHub.Domain
{
    internal class DomainException : Exception
    {


        public DomainException(string message) : base(message)
        {

        }
    }
}
