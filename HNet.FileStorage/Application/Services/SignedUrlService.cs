using HNet.FileStorage.API.Application.Abstractions;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace HNet.FileStorage.API.Application.Services
{

    public class SignedUrlService : ISignedUrlService
    {

        private readonly string _secret;

        public SignedUrlService(IConfiguration config)
        {
            _secret = config["SignedUrl:Secret"]!;
        }

        public string Generate(string path, TimeSpan ttl)
        {
            var expires = DateTimeOffset.UtcNow.Add(ttl).ToUnixTimeSeconds();

            var payload = $"{path}:{expires}";

            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(_secret));
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
            var signature = Convert.ToHexString(hash);

            return $"{path}?expires={expires}&signature={signature}";
        }

        public bool Validate(string path, long expires, string signature)
        {
            if (DateTimeOffset.UtcNow.ToUnixTimeSeconds() > expires)
                return false;

            var payload = $"{path}:{expires}";

            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(_secret));
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
            var expected = Convert.ToHexString(hash);

            return expected == signature;
        }

        private byte[] Sign(byte[] data)
        {
            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(_secret));
            return hmac.ComputeHash(data);
        }

        private static string Base64(byte[] bytes)
            => Convert.ToBase64String(bytes);

        private static byte[] FromBase64(string str)
            => Convert.FromBase64String(str);
    }

}
