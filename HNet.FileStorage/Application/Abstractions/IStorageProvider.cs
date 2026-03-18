using HNet.FileStorage.API.Models;

namespace HNet.FileStorage.API.Application.Abstractions
{
    public interface IStorageProvider
    {
        string GetName();

        Task SaveAsync(FileMetadata metadata,
            Stream content, CancellationToken ct);

        //Task<string> UploadAsync(
        //Stream stream,
        //string contentType,
        //CancellationToken ct);

        //Task<Stream> DownloadAsync(
        //    string key,
        //    CancellationToken ct);

        //Task DeleteAsync(
        //    string key,
        //    CancellationToken ct);
    }
}
