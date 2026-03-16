namespace HNet.FileStorage.Models
{
    public class FileMetadata
    {

        public static readonly IReadOnlyList<string> AllowedExtensions = ["jpg", "png"];

        public Guid Id { get; set; }
        public string FileName { get; set; } = default!;
        public string ContentType { get; set; } = default!;
        public string OwnerId { get; set; } = default!;
        public string StoragePath { get; set; } = default!;
        public string FileExtension { get; set; } = default!;
        public DateTime CreatedAt { get; set; }
        public DateTime ModifiedAt { get; set; }
        public bool IsDeleted { get; set; }
        private FileMetadata() { }

        public FileMetadata(string fileName, string contentType, string ownerId, string storagePath, string fileExtension)
        {
            Id = Guid.NewGuid();
            FileName = fileName;
            ContentType = contentType;
            OwnerId = ownerId;
            StoragePath = storagePath;
            if(!AllowedExtensions.Contains(fileExtension)) throw new ArgumentException("File extension not allowed.");
            FileExtension = fileExtension;
            CreatedAt = DateTime.UtcNow;
            ModifiedAt = DateTime.UtcNow;
            IsDeleted = false;
        }
    }
}
