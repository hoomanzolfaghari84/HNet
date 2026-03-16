namespace HNet.Social.Contracts.DTO
{
    public sealed record CreatePostRequest(
                        Guid AuthorProfileId,
                        string Content);
    public sealed record EditPostRequest(
                        Guid AuthorProfileId,
                        string Content);

    public sealed record GetAllPostsRequest(Guid? AuthorProfileId, Guid? UserId = null);

    public sealed record GetPostPreviewResponse(Guid PostId, Guid AuthurId, string Text);
}
