using HNet.FileStorage.API.Models;

namespace HNet.FileStorage.API.Application.Abstractions
{
    public interface IStorageProvider
    {
        string GetName();
        Task SaveAsync(FileMetadata metadata,
            Stream content, CancellationToken ct);
        Task TryDeleteAsync(FileMetadata metadata, CancellationToken ct);
        Task<Stream> OpenReadAsync(FileMetadata metadata, CancellationToken ct);
    }
}
