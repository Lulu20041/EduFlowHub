using EduFlowHub.Application.Abstractions.Files;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduFlowHub.Infrastracture.Files
{
    public class LocalFileStorage : IFileStorage
    {
        private const int _bufferSize = 51200;

        private readonly string _rootPath;

        public LocalFileStorage(IOptions<FileStorageOptions> options)
        {
            _rootPath = Path.GetFullPath(options.Value.RootPath);

            Directory.CreateDirectory(_rootPath);
        }

        public async Task<string> SaveAsync(Stream source, string extension, string folder, CancellationToken ct = default)
        {
            var fileName = $"{Guid.NewGuid():N}{extension}";

            var relativeKey = string.IsNullOrEmpty(folder)
                ? fileName : $"{folder}/{fileName}";

            var absolutePath = ResolvePath(relativeKey);

            Directory.CreateDirectory(Path.GetDirectoryName(absolutePath)!);

            await using (var target = new FileStream(
                absolutePath, FileMode.CreateNew, FileAccess.Write, FileShare.None, _bufferSize, true)
                )
            {
                await source.CopyToAsync(target,ct) ;
            }

            return relativeKey;
        }

        public Task<bool> ExistsAsync(string storageKey, CancellationToken ct = default) =>
            Task.FromResult(File.Exists(ResolvePath(storageKey)));

        public Task<Stream?> OpenReadAsync(string storageKey, CancellationToken ct = default)
        {
            var path = ResolvePath(storageKey);

            Stream? stream = File.Exists(path)
                ? new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read,
                _bufferSize, true)
                : null;

            return Task.FromResult(stream);
        }

        public Task DeleteAsync(string storageKey, CancellationToken ct = default)
        {
            File.Delete(ResolvePath(storageKey));
            return Task.CompletedTask;
        }

        private string ResolvePath(string storageKey)
        {
            var fullPath = Path.GetFullPath(Path.Combine(_rootPath, storageKey));

            var relative = Path.GetRelativePath(_rootPath, fullPath);

            if (relative.StartsWith("..") || Path.IsPathRooted(relative))
                throw new InvalidOperationException("Storage key escapes the storage root");

            return fullPath;
        }
    }
}
