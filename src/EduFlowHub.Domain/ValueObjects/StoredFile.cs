using System;
using System.Collections.Generic;
using System.Text;

namespace EduFlowHub.Domain.ValueObjects
{
    public sealed class StoredFile
    {
        public string StorageKey { get; private set; } = string.Empty;

        public string Name { get; private set; } = string.Empty;

        public long SizeBytes { get; private set; }

        private StoredFile() { }

        public StoredFile(string storageKey, string name, long sizeBytes)
        {
            if (string.IsNullOrWhiteSpace(storageKey))
                throw new DomainException("Storage key is required");

            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException("Name is required");

            if (sizeBytes < 0)
                throw new DomainException("File is empty");

            StorageKey = storageKey;
            Name = name;
            SizeBytes = sizeBytes;
        }

        public string Extension => Path.GetExtension(StorageKey);
    }
}
