using System;
using System.Collections.Generic;
using System.Text;

namespace EduFlowHub.Infrastracture.Files
{
    public sealed class FileStorageOptions
    {
        public const string SectionName = "Storage";

        public string RootPath { get; set; } = "storage";
    }
}
