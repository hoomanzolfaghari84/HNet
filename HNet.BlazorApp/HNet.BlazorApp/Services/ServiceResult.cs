namespace HNet.BlazorApp.Services
{
    public class ServiceResult
    {
        public bool Success { get; set; }
        public string? Error { get; set; }

        public static ServiceResult Ok() =>
            new() { Success = true };

        public static ServiceResult Fail(string error) =>
            new() { Success = false, Error = error };
    }

    public class ServiceResult<T> : ServiceResult
    {
        public T? Data { get; set; }

        public static ServiceResult<T> Ok(T value) =>
            new() { Success = true, Data = value };

    }
}
