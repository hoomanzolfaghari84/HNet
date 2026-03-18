using HNet.FileStorage.API.Application.Abstractions;
using HNet.FileStorage.API.Models;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace HNet.FileStorage.API.Infrastructure.Storage
{
    public class LocalStorageProvider : IStorageProvider
    {
        public string Name => "Local";
        public string DefaultBucket => "uploads";
        private readonly string _rootPath;

        public string GetName() => Name;

        public LocalStorageProvider(IWebHostEnvironment env)
        {
            _rootPath = Path.Combine(env.ContentRootPath, "Storage"); //Path.Combine(env.ContentRootPath, DefaultBucket);
            Directory.CreateDirectory(_rootPath);
        }
        public Task<Stream> GetAsync(Guid fileId)
        {
            var path = Directory.GetFiles(_rootPath)
                            .FirstOrDefault(f => Path.GetFileNameWithoutExtension(f) == fileId.ToString());
            if (path == null) throw new FileNotFoundException();
            return Task.FromResult<Stream>(File.OpenRead(path));
        }

        public async Task SaveAsync(FileMetadata metadata,
            Stream content, CancellationToken ct = default)
        {

            var fullPath = Path.Combine(_rootPath, metadata.StorageKey);
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

            using var fileStream = new FileStream(fullPath, FileMode.Create, FileAccess.Write);
            var task = content.CopyToAsync(fileStream, ct);
            await task;
            if(!task.IsCompletedSuccessfully || task.IsCanceled)
            {
                Directory.Delete(fullPath, true);
            }
        }

        public Task TryDeleteAsync(FileMetadata metadata, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public Task<Stream> OpenReadAsync(FileMetadata metadata, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        //public string GetPublicUrl(string key)
        //{
        //    return $"/files/{key}";
        //}
    }
}
