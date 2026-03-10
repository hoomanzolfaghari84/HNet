using System;
using System.Collections.Generic;
using System.Text;

namespace HNet.Social.Application.Posts
{
    public sealed record CreatePostCommand(Guid AuthorProfileId, Guid UserId, string Text);
    public sealed record EditPostCommand(Guid PostId, Guid UserId, Guid ProfileId, string Text);
    public sealed record DeletePostCommand(Guid PostId, Guid UserId, Guid ProfileId);
    public sealed record LikePostCommand(Guid PostId, Guid LikerProfileId);

    // comment
    public sealed record CommentPostCommand(Guid PostId, Guid CommenterProfileId, string CommentText);
    public sealed record DeleteCommentCommand(Guid PostId, Guid CommentId);

}
