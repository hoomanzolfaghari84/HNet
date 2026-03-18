using HNet.FileStorage.API.Models;

namespace HNet.FileStorage.API.Application.Abstractions
{
    public interface IUploadSessionStore
    {
        Task SaveAsync(UploadSession session, TimeSpan ttl, CancellationToken ct = default);
        Task<UploadSession?> GetAsync(Guid uploadId, CancellationToken ct = default);
        Task DeleteAsync(Guid uploadId, CancellationToken ct = default);
    }
}
