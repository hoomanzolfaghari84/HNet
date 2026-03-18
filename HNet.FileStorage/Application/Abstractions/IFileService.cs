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
        Task<string> GetUploadUrlAsync(string fileName,
            string bucket, string contentType, string extension, int size, TimeSpan ttl);
        Task<FileMetadata?> GetFileAsync(Guid id, CancellationToken ct);
    }
}
