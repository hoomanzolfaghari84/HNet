using HNet.FileStorage.API.Application.Abstractions;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace HNet.FileStorage.API.Application.Services
{

    public class SignedUrlService : ISignedUrlService // TODO: sign the full request path + method
    {

        private readonly string _secret;

        public SignedUrlService(IConfiguration config)
        {
            _secret = config["SignedUrl:Secret"] ?? throw new InvalidOperationException("Missing SignedUrl:Secret in configuration.");
        }

        public string GenerateToken(Guid id, string endpoint, TimeSpan ttl)
        {
            var expires = DateTimeOffset.UtcNow.Add(ttl).ToUnixTimeSeconds();

            // this must match Validate()
            var payload = $"{endpoint}:{id}:{expires}";

            var signature = ComputeHmacHex(payload);

            return $"{signature},{expires}";
        }

        public bool Validate(Guid id, string endpoint, long expires, string signature)
        {
            if (DateTimeOffset.UtcNow.ToUnixTimeSeconds() > expires)
                return false;

            var payload = $"{endpoint}:{id}:{expires}";

            var expected = ComputeHmacHex(payload);

            return CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(expected),
                Encoding.UTF8.GetBytes(signature)
            );
        }

        private string ComputeHmacHex(string payload)
        {
            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(_secret));
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
            return Convert.ToHexString(hash);
        }

        //private byte[] Sign(byte[] data)
        //{
        //    using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(_secret));
        //    return hmac.ComputeHash(data);
        //}

        //private static string Base64(byte[] bytes)
        //    => Convert.ToBase64String(bytes);

        //private static byte[] FromBase64(string str)
        //    => Convert.FromBase64String(str);
    }

}
