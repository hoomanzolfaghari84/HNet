using System;
using System.Collections.Generic;
using System.Text;

namespace HNet.FileStorage.Contracts
{
    public record DirectFileUploadRequest( // used by internal services gRPC
        string FileName,
        string Bucket,
        string ContentType,
        string Extension,
        int Size
        );

    public record GetUploadUrlRequest( // used by internal services gRPC
        string FileName,
        string Bucket,
        string ContentType,
        string Extension,
        int Size,
        int TtlMinutes = 5
        );

    public record GetUploadUrlResponse(Guid FileId, string Url); // used by frontend to upload


}
