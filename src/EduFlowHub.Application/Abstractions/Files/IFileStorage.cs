using System;
using System.Collections.Generic;
using System.Text;

namespace EduFlowHub.Application.Abstractions.Files
{
    public interface IFileStorage
    {
        Task<string> SaveAsync(Stream source, string extension, string folder, CancellationToken ct = default);

        Task<Stream?> OpenReadAsync(string storageKey, CancellationToken ct = default);

        Task<bool> ExistsAsync(string storageKey, CancellationToken ct = default);

        Task DeleteAsync(string storageKey, CancellationToken ct = default);
    }
}
