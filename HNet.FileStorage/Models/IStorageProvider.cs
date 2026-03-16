namespace HNet.FileStorage.Models
{
    public interface IStorageProvider
    {
        Task<Guid> SaveAsync(IFormFile file);
        Task<Stream> GetAsync(Guid fileId);
    }
}
