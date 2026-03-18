using HNet.FileStorage.API.Application.Abstractions;
using HNet.FileStorage.API.Models;

namespace HNet.FileStorage.API.Infrastructure.Persistence
{
    public class FileRepository : IFileRepository
    {
        public Task AddAsync(FileMetadata file, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public Task DeleteAsync(FileMetadata file, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public Task<FileMetadata?> GetAsync(Guid id, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public Task SaveChangesAsync(CancellationToken ct)
        {
            throw new NotImplementedException();
        }
    }
}
