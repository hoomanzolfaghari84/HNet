using HNet.FileStorage.API.Application.Abstractions;
using HNet.FileStorage.API.Models;
using HNet.FileStorage.API.Options;
using Microsoft.Extensions.Options;

namespace HNet.FileStorage.API.Application.Services
{
    public class FileService(IFileRepository repository,
                            IStorageProvider storageProvider,
                            ISignedUrlService signedUrlService,
                            IUploadSessionStore uploadSessionStore,
                            IOptions<FileStorageSettings> options) : IFileService
    {
        private readonly IFileRepository _repository = repository;
        private readonly IStorageProvider _storageProvider = storageProvider;
        private readonly ISignedUrlService _signedUrlService = signedUrlService;
        private readonly IUploadSessionStore _uploadSessionStore = uploadSessionStore;
        private readonly FileStorageSettings _settings = options.Value;
    
        public async Task<FileMetadata> SaveFileAsync( // This should only be used for internal trusted clients with small files
            Stream content,
            string fileName,
            string bucket,
            string contentType,
            string extension,
            CancellationToken ct = default) 
        {
            // TODO: This function should be one transaction and if cancelled no trace of the file should exist in the logic, i think. maybe for archive it can

            extension = NormalizeExtension(extension);
            EnsureBucketExists(bucket);

            if (!content.CanSeek)
                throw new InvalidOperationException("Content stream must be seekable.");

            var fileId = Guid.NewGuid();
            // (local path or cloud key later)
            var storageKey = StorageKeyGenerator.Generate(bucket, extension, fileId);
            var size = content.Length;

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

            try
            {
                await _storageProvider.SaveAsync(metadata, content, ct);

                await _repository.AddAsync(metadata, ct);
                await _repository.SaveChangesAsync(ct);

                return metadata;
            }
            catch
            {
                // rollback
                await _storageProvider.TryDeleteAsync(metadata, ct);
                throw;
            }
        }

        public async Task<FileMetadata?> GetFileAsync(Guid id, CancellationToken ct = default) 
        {
            return await _repository.GetAsync(id, ct);
        }

        // DOWNLOAD
        public async Task<string> GetDownloadUrlAsync(FileMetadata metadata, TimeSpan ttl) 
        {
            
            var token = _signedUrlService.GenerateToken(metadata.Id, "download", ttl);
            return $"/download/{metadata.Id}?token={token}";
        }

        public async Task<(Stream Stream, string ContentType, string FileName)> DownloadFromUrlAsync( // For external clients (front-end)
            Guid fileId,
            string token,
            CancellationToken ct = default)
        {
            var parts = token.Split(',');
            var signature = parts[0];
            var expires = long.Parse(parts[1]);

            if (!_signedUrlService.Validate(fileId, "download", expires, signature))
                throw new UnauthorizedAccessException("Invalid signed URL"); // this might be security breach.

            var metadata = await _repository.GetAsync(fileId, ct)
            ?? throw new FileNotFoundException();

            var stream = await _storageProvider.OpenReadAsync(metadata, ct);

            return (stream, metadata.ContentType, metadata.FileName);
        }

        // UPLOAD

        public async Task<(Guid,string)> GetUploadUrlAsync(
            string fileName,
            string bucket,
            string contentType,
            string extension,
            long size,
            TimeSpan ttl,
            CancellationToken ct = default)
        {

            extension = NormalizeExtension(extension);
            EnsureBucketExists(bucket);

            Guid uploadId = Guid.NewGuid();

            UploadSession uploadSession = new()
            {
                UploadId = uploadId,
                Bucket = bucket,
                ContentType = contentType,
                Extension = extension,
                FileName = fileName,
                Size = size,
            };
            
            // generate pre-signed upload endpoint
            var token = _signedUrlService.GenerateToken(uploadId, "upload", ttl);

            //var path = $"/upload/{uploadId}";
            //var signature = _signedUrlService.Generate(uploadId, path, ttl);

            await _uploadSessionStore.SaveAsync(uploadSession, ttl, ct);
            
            return (uploadId, $"/upload/{uploadId}?token={token}"); // TODO: to prevent signature reuse accross other endpoints I might include the whole url path in the signature.
        }

        public async Task<Guid> UploadFromUrlAsync(Stream content, Guid uploadId, string token, CancellationToken ct = default) // For external clients (front-end)
        {
            if (!content.CanSeek)
                throw new InvalidOperationException("Content stream must be seekable.");

            var parts = token.Split(',');
            var signature = parts[0];
            var expires = long.Parse(parts[1]);

            if (!_signedUrlService.Validate(uploadId, "upload", expires, signature))
                throw new UnauthorizedAccessException("Invalid signed URL");

            var uploadSession = await _uploadSessionStore.GetAsync(uploadId, ct) 
                ?? throw new InvalidOperationException("Upload session not found");
            await _uploadSessionStore.DeleteAsync(uploadId, ct); // Maybe add atomic consume later

            if (content.Length != uploadSession.Size)
                throw new InvalidOperationException("File size mismatch");

            Guid fileId = Guid.NewGuid();
            // (local path or cloud key later)
            var storageKey = StorageKeyGenerator.Generate(uploadSession.Bucket, uploadSession.Extension, fileId);

            //TODO: check that the content matches the promised metadata.
            var metadata = new FileMetadata(
                fileId,
                uploadSession.FileName,
                uploadSession.ContentType,
                storageKey,
                bucket: uploadSession.Bucket,
                storageProvider: _storageProvider.GetName(),
                fileExtension: uploadSession.Extension,
                size: uploadSession.Size
            );

            try
            {
                await _storageProvider.SaveAsync(metadata, content, ct);

                await _repository.AddAsync(metadata, ct);
                await _repository.SaveChangesAsync(ct);
            }
            catch
            {
                await _storageProvider.TryDeleteAsync(metadata, ct);
                throw;
            }

            return metadata.Id;
            
        }

        
        // Utils

        private string NormalizeExtension(string extension)
        {
            return extension.Trim('.').ToLowerInvariant();
        }

        private void EnsureBucketExists(string bucket)
        {
            if (!_settings.Buckets.Contains(bucket))
                throw new InvalidOperationException($"Bucket '{bucket}' is not configured.");
        }
    }
}

