
namespace HNet.FileStorage.API.Application.Abstractions
{
    public interface ISignedUrlService
    {
        public string GenerateToken(Guid id, string endpoint, TimeSpan ttl);
        bool Validate(Guid id, string endpoint, long expires, string signature);
        //public string[] ParseToken(string token);
        
    }
}
