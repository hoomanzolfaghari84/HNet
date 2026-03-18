using HNet.FileStorage.API.Application.Abstractions;
using HNet.FileStorage.API.Models;
using HNet.FileStorage.API.Options;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;

namespace HNet.FileStorage.API.Application.Services
{
    public class FileService(IFileRepository repository,
        IStorageProvider storageProvider,
        ISignedUrlService signedUrlService,
        IOptions<FileStorageSettings> options) : IFileService
    {
        private readonly IFileRepository _repository = repository;
        private readonly IStorageProvider _storageProvider = storageProvider;
        private readonly ISignedUrlService _signedUrlService = signedUrlService;
        private readonly FileStorageSettings _settings = options.Value;
        public async Task<FileMetadata> SaveFileAsync(Stream content, // This is used for internal trusted clients with small files
            string fileName,
            string bucket,
            string contentType,
            string extension,
            CancellationToken ct = default) // TODO: This function should be one transaction and if cancelled no trace of the file should exist in the logic, i think. maybe for archive it can
        {

            extension = extension.Trim('.').ToLowerInvariant();
            if (!_settings.Buckets.Contains(bucket)) throw new Exception("Bucket not available");
            Guid fileId = Guid.NewGuid();

            // (local path or cloud key later)
            var storageKey = StorageKeyGenerator.Generate(bucket, extension, fileId);

            var size = content.Length;

            // Create metadata
            var metadata = new FileMetadata(
                fileId,
                fileName,
                contentType,
                storageKey,
                bucket: bucket,
                storageProvider: _storageProvider.GetName(),
                fileExtension: extension,
                size: size
            );

            // Save file to storage provider
            await _storageProvider.SaveAsync(metadata, content, ct);

            await _repository.AddAsync(metadata, ct);
            await _repository.SaveChangesAsync(ct);

            return metadata;
        }

        public async Task<string> GetDownloadUrlAsync(FileMetadata metadata, TimeSpan ttl)
        {
            var urlPath = $"/files/{metadata.StorageKey}";
            return _signedUrlService.Generate(urlPath, ttl);
        }

        public async Task<string> GetUploadUrlAsync(string fileName,
            string bucket,
            string contentType,
            string extension,
            int size,
            TimeSpan ttl)
        {

            extension = extension.Trim('.').ToLowerInvariant();
            if (!_settings.Buckets.Contains(bucket)) throw new Exception("Bucket not available");
            Guid fileId = Guid.NewGuid();

            // (local path or cloud key later)
            var storageKey = StorageKeyGenerator.Generate(bucket, extension, fileId);

            // Example: generate pre-signed upload endpoint (PUT)
            var urlPath = $"/upload/{storageKey}";
            var signedUrl = _signedUrlService.Generate(urlPath, ttl);

            //var metadata = new FileMetadata(
            //    fileId,
            //    fileName,
            //    contentType,
            //    storageKey,
            //    bucket: bucket,
            //    storageProvider: _storageProvider.GetName(),
            //    fileExtension: extension,
            //    size: size
            //);

            //await _repository.AddAsync(metadata, ct);
            //await _repository.SaveChangesAsync(ct);

            return signedUrl;
        }

        public Task<FileMetadata?> GetFileAsync(Guid id, CancellationToken ct = default)
        {
            return _repository.GetAsync(id, ct);
        }
    }
}



//        public async Task<FileMetadata> UploadAsync(
//            Stream stream,
//            string fileName,
//            string contentType,
//            long size,
//            CancellationToken ct)
//        {
//            var key = await _storage.UploadAsync(stream, contentType, ct);

//            var file = new FileMetadata
//            {
//                Id = Guid.NewGuid(),
//                FileName = fileName,
//                ContentType = contentType,
//                Size = size,
//                StorageKey = key,
//                Bucket = "files"
//            };

//            await _repository.AddAsync(file, ct);

//            return file;
//        }

//        public async Task<Stream?> DownloadAsync(Guid id, CancellationToken ct)
//        {
//            var file = await _repository.GetAsync(id, ct);

//            if (file == null)
//                return null;

//            return await _storage.DownloadAsync(file.StorageKey, ct);
//        }
//    }

//}
