using EduFlowHub.Application.Abstractions.Files;

namespace EduFlowHub.Api.Infrastacture
{
    public sealed class FileForm : IFileForm
    {
        private readonly Microsoft.AspNetCore.Http.IFormFile _file;

        public FileForm(Microsoft.AspNetCore.Http.IFormFile file) => _file = file;

        public string FileName => _file.FileName;

        public long Length => _file.Length;

        public Stream OpenReadStream() => _file.OpenReadStream();
    }
}
