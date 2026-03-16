using HNet.Social.Domain.Contracts;
using HNet.Social.Domain.Models.Profiles;
using HNet.Social.Domain.Models.Posts;
using System;
using System.Collections.Generic;
using System.Text;

namespace HNet.Social.Application.Posts.Handlers
{
    public sealed class GetPostHandler
    {
        private readonly IPostRepository _posts;

        public GetPostHandler(IPostRepository posts)
        {
            _posts = posts;
        }


        public async Task<Post> Handle(GetPostQuery query, CancellationToken ct)
        {
            var post = await _posts.GetAsync(query.PostId,ct) ?? throw new Exception("Post not found");
            return post;
        }

        public async Task<List<Post>> Handle(GetAllPostsQuery query, CancellationToken ct)
        {
            var posts = await _posts.GetAllAsync(query.ProfileId, query.UserId, ct);
            return posts;
        }
    }
}
