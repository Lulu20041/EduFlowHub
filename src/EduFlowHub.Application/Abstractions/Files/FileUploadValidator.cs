using EduFlowHub.Domain.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EduFlowHub.Application.Abstractions.Files
{
    public static class FileUploadValidator
    {
        public const long MaxFileSize = 41943040L;

        private static readonly Dictionary<string, FileFormat> AllowedExtensions
            = new(StringComparer.OrdinalIgnoreCase)
            {
                [".pdf"] = FileFormat.PDF,
                [".jpg"] = FileFormat.JPG,
                [".jpeg"] = FileFormat.JPG,
                [".png"] = FileFormat.PNG,
                [".webp"] = FileFormat.WEBP,
                [".doc"] = FileFormat.DOC,
                [".docx"] = FileFormat.DOCX
            };

        public static string AllowedExtensionsToUse
            => string.Join(", ", AllowedExtensions.Keys);

        public static bool IsAllowedExtension(string? fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return false;

            return AllowedExtensions.ContainsKey(Path.GetExtension(fileName));
        }

        public static (FileFormat format, string extension)? TryCheckFormat(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return null;

            var extension = Path.GetExtension(fileName);

            return AllowedExtensions.TryGetValue(extension, out var format)
                ? (format, extension.ToLowerInvariant())
                : null;
        }

        public static (FileFormat Format, string Extension) ValidateMetadata(
            string fileName, long sizeBytes)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                throw new ValidationException("File name is required");


            var resolved = TryCheckFormat(fileName)
                ?? throw new UnsupportedFormatException(
                    $"Format '{Path.GetExtension(fileName)}' is not supported. " +
                    $"Allowed: {AllowedExtensionsToUse}");

            return resolved;
        }
    }
}
