using HNet.FileStorage.Models;

namespace HNet.FileStorage.Infrastructure
{
    public class LocalStorageProvider : IStorageProvider
    {
        private readonly string _basePath = Path.Combine(Directory.GetCurrentDirectory(), "uploads");
        public Task<Stream> GetAsync(Guid fileId)
        {
            var path = Directory.GetFiles(_basePath)
                            .FirstOrDefault(f => Path.GetFileNameWithoutExtension(f) == fileId.ToString());
            if (path == null) throw new FileNotFoundException();
            return Task.FromResult<Stream>(File.OpenRead(path));
        }

        public async Task<Guid> SaveAsync(IFormFile file)
        {
            Directory.CreateDirectory(_basePath);
            var id = Guid.NewGuid();
            var path = Path.Combine(_basePath, id.ToString() + Path.GetExtension(file.FileName));
            using var stream = File.Create(path);
            await file.CopyToAsync(stream);
            return id;
        }
    }
}
