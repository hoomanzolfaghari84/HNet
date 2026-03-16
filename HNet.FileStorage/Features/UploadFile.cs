
namespace HNet.FileStorage.Features
{
    public static class UploadFile
    {
        public record Request();

        public static void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("upload", async (Request request
                ) =>
            {
                

            });
        }
    }
}
