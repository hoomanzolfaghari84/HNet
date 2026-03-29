using HNet.FileStorage.API.Models;

namespace HNet.FileStorage.API.Application.Abstractions
{
    public interface IFileService
    {
        Task<FileMetadata> SaveFileAsync(Stream content,
            string fileName,
            string bucket,
            string contentType,
            string extension,
            CancellationToken ct);
        Task<string> GetDownloadUrlAsync(FileMetadata metadata, TimeSpan ttl);
        Task<(Guid, string)> GetUploadUrlAsync(string fileName,
            string bucket, string contentType, string extension, long size, TimeSpan ttl, CancellationToken ct);

        Task<Guid> UploadFromUrlAsync(Stream content, Guid uploadId, string token, CancellationToken ct = default);
        Task<(Stream Stream, string ContentType, string FileName)> DownloadFromUrlAsync(
            Guid fileId,
            string token,
            CancellationToken ct = default);
        Task<FileMetadata?> GetFileAsync(Guid id, CancellationToken ct);
    }
}
