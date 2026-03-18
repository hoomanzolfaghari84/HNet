using HNet.FileStorage.API.Models;

namespace HNet.FileStorage.API.Application.Abstractions
{
    public interface IFileRepository
    {
        Task AddAsync(FileMetadata file, CancellationToken ct);

        Task<FileMetadata?> GetAsync(Guid id, CancellationToken ct);

        Task DeleteAsync(FileMetadata file, CancellationToken ct);

        Task SaveChangesAsync(CancellationToken ct);
    }
}
