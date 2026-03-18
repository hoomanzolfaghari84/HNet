namespace HNet.FileStorage.API.Models
{
    public class FileMetadata
    {
        public Guid Id { get; private set; }
        //public Guid OwnerId { get; private set; }
        public string FileName { get; private set; } = default!; // Original file name used as a display name
        public string ContentType { get; private set; } = default!;
        public string FileExtension { get; private set; } = default!;
        public long Size { get; private set; }

        // Storage information
        public string StorageKey { get; private set; } = default!; // unique key inside storage
        public string Bucket { get; private set; } = default!;
        public string StorageProvider { get; private set; } = default!; // local, s3, etc.

        // Lifecycle
        public DateTime CreatedAt { get; private set; }
        public DateTime ModifiedAt { get; private set; }

        public bool IsDeleted { get; private set; }
        public DateTime? DeletedAt { get; private set; }

        // Future Stuff:
        //public string? Checksum { get; private set; }
        //public string? ETag { get; private set; }
        //public string? MetadataJson { get; private set; }

        private FileMetadata() { }

        public FileMetadata(
            string fileName,
            //Guid ownerId,
            string contentType,
            string storageKey,
            string bucket,
            string storageProvider,
            string fileExtension,
            long size)
        {
            Id = Guid.NewGuid();
            Construct(fileName,
            //Guid ownerId,
            contentType,
            storageKey,
            bucket,
            storageProvider,
            fileExtension,
            size);
        }

        public FileMetadata(
            Guid id,
            string fileName,
            //Guid ownerId,
            string contentType,
            string storageKey,
            string bucket,
            string storageProvider,
            string fileExtension,
            long size)
        {
            Id = id;
            Construct(fileName,
            //Guid ownerId,
            contentType,
            storageKey,
            bucket,
            storageProvider,
            fileExtension,
            size);
        }


        private void Construct(string fileName,
            //Guid ownerId,
            string contentType,
            string storageKey,
            string bucket,
            string storageProvider,
            string fileExtension,
            long size)
        {
            //OwnerId = ownerId;
            FileName = fileName;
            ContentType = contentType;
            StorageKey = storageKey;
            Bucket = bucket;
            StorageProvider = storageProvider;

            FileExtension = NormalizeExtension(fileExtension);
            Size = size;

            CreatedAt = DateTime.UtcNow;
            ModifiedAt = DateTime.UtcNow;
        }

        public void MarkDeleted()
        {
            IsDeleted = true;
            DeletedAt = DateTime.UtcNow;
            ModifiedAt = DateTime.UtcNow;
        }

        private static string NormalizeExtension(string ext)
        {
            if (string.IsNullOrWhiteSpace(ext))
                throw new ArgumentException("Invalid file extension.");

            return ext.Trim().ToLowerInvariant().Replace(".", "");
        }
    }
}
