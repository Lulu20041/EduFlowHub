using System;
using System.Collections.Generic;
using System.Text;

namespace EduFlowHub.Application.Abstractions.Files
{
    public interface IFileForm
    {
        string FileName { get; }

        long Length { get; }

        Stream OpenReadStream();
    }
}
