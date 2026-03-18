namespace HNet.FileStorage.API.Application.Services
{
    public static class StorageKeyGenerator
    {
        private const int SPLIT_LENGTH = 2;
        
        public static string Generate(string bucket, string extension, Guid fileId)
        {
            string idstr = fileId.ToString();
            var now = DateTime.UtcNow;
            extension = extension.Trim('.').ToLowerInvariant();
            return $"{bucket}/{now:yyyy}/{now:MM}/" +
                $"{idstr[..SPLIT_LENGTH]}/{idstr.Substring(SPLIT_LENGTH, SPLIT_LENGTH)}/" +
                $"{idstr[SPLIT_LENGTH..]}.{extension}";
        }
    }
}
