using System;
using System.Collections.Generic;
using System.Text;

namespace HNet.FileStorage.Contracts
{
    public class FileInfoDTO
    {
        public Guid Id { get; set; }

        public string FileName { get; set; } = default!;

        public string ContentType { get; set; } = default!;

        public long Size { get; set; }
    }

    public class FileUploadResult
    {
        public Guid Id { get; set; }

        public string Url { get; set; } = default!;
    }

    public class UploadTokenPayload
    {
        public Guid FileId { get; set; }

        public string FileName { get; set; } = default!;

        public string ContentType { get; set; } = default!;

        public long Size { get; set; }

        public string Bucket { get; set; } = default!;

        public long Exp { get; set; }
    }
}
