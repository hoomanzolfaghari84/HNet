using HNet.FileStorage.API.Application.Abstractions;
using HNet.FileStorage.API.Models;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace HNet.FileStorage.API.Infrastructure.Cache
{
    public class UploadSessionStore : IUploadSessionStore
    {
        private static readonly JsonSerializerOptions SerializerOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        private readonly IDistributedCache _cache;

        public UploadSessionStore(IDistributedCache cache)
        {
            _cache = cache;
        }

        public async Task DeleteAsync(Guid uploadId, CancellationToken ct = default)
        {
            await _cache.RemoveAsync(BuildKey(uploadId), ct);
        }

        public async Task<UploadSession?> GetAsync(Guid uploadId, CancellationToken ct = default)
        {
            var json = await _cache.GetAsync(BuildKey(uploadId), ct);
            if (json is null)
                return null;

            return JsonSerializer.Deserialize<UploadSession>(json, SerializerOptions);
        }

        public async Task SaveAsync(UploadSession session, TimeSpan ttl, CancellationToken ct = default)
        {
            var json = JsonSerializer.SerializeToUtf8Bytes(session, SerializerOptions);

            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = ttl,
                //SlidingExpiration (TODO)
            };

            await _cache.SetAsync(BuildKey(session.UploadId), json, options, ct);
        }

        public async Task<UploadSession?> ConsumeAsync(Guid uploadId, CancellationToken ct = default) // TODO: Make this actually atomic
        {
            var key = BuildKey(uploadId);

            var json = await _cache.GetAsync(key, ct);
            if (json is null)
                return null;

            await _cache.RemoveAsync(key, ct);

            return JsonSerializer.Deserialize<UploadSession>(json, SerializerOptions);
        }


        private static string BuildKey(Guid uploadId)
        {
            return $"upload-session:{uploadId}";
        }
    }
}
