using System;
using System.Collections.Generic;
using System.Text;

namespace HNet.Social.Application.Posts
{
    public sealed record GetPostQuery(Guid PostId);
    public sealed record GetAllPostsQuery(Guid? ProfileId = null, Guid? UserId=null);

}
