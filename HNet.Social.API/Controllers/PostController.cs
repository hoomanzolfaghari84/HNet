using HNet.Social.Application.Posts;
using HNet.Social.Application.Posts.Handlers;
using HNet.Social.Contracts.DTO;
using Microsoft.AspNetCore.Mvc;

namespace HNet.Social.API.Controllers
{
    [ApiController]
    [Route("api/posts")]
    public sealed class PostsController : ControllerBase
    {
        //[HttpGet]
        //public async Task<IActionResult> GetAll(
        //    GetAllPostsRequest request,
        //    GetPostsHandler)

        [HttpPost]
        public async Task<IActionResult> Create(
        CreatePostRequest request,
        CreatePostHandler handler,
        CancellationToken ct)
        {
            Guid userId = Guid.NewGuid(); // TODO: Authorize

            var id = await handler.Handle(
                new CreatePostCommand(
                    request.AuthorProfileId,
                    userId,
                    request.Content),
                ct);

            return Created($"/api/posts/{id}", new { id });
        }

        [HttpPut("{postId}")]
        public async Task<IActionResult> Edit(
        [FromRoute] Guid postId,
        [FromBody] EditPostRequest request,
        EditPostHandler handler,
        CancellationToken ct)
        {
            Guid userId = Guid.NewGuid(); // TODO: Authorize
            
            await handler.Handle(
                new EditPostCommand(postId,
                                    userId,
                                    request.AuthorProfileId,
                                    request.Content),
                    ct);

            return NoContent();
        }

        [HttpPost("/{postId}/like")]
        public async Task<IActionResult> Like(
            [FromRoute] Guid postId,
            [FromBody] Guid likerProfileId,
            LikePostHandler handler,
            CancellationToken ct)
        {
            await handler.Handle(
                    new LikePostCommand(postId, likerProfileId),
                    ct
                );

            return NoContent();
        }

        [HttpDelete("/{postId}")]
        public async Task<IActionResult> Delete(
            [FromRoute] Guid postId,
            DeletePostHandler handler,
            CancellationToken ct
            )
        {

            

            return NoContent();
        }

        
    }
}
