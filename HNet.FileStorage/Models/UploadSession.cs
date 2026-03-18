namespace HNet.FileStorage.API.Models
{
    public class UploadSession
    {
        public Guid UploadId { get; set; }

        public string FileName { get; set; } = default!;
        public string Bucket { get; set; } = default!;
        public string ContentType { get; set; } = default!;
        public string Extension { get; set; } = default!;
        public long Size { get; internal set; }
        //public DateTime ExpiresAt { get; set; }

    }
}
