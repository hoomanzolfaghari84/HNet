
namespace HNet.FileStorage.API.Application.Abstractions
{
    public interface ISignedUrlService
    {
        public string Generate(string path, TimeSpan ttl);
    }
}
