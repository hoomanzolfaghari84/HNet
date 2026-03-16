using HNet.Social.Domain.Contracts;
using HNet.Social.Application.Abstractions;
using HNet.Social.Domain.Models.Posts;
using System;
using System.Collections.Generic;
using System.Text;

namespace HNet.Social.Application.Posts.Handlers
{
    public sealed class DeletePostHandler
    {

        private readonly IPostRepository _posts;
        private readonly IUnitOfWork _uow;
        private readonly IEventDispatcher _events;

        public DeletePostHandler(
            IPostRepository posts,
            IUnitOfWork uow,
            IEventDispatcher events)
        {
            _posts = posts;
            _uow = uow;
            _events = events;
        }

        public async Task Handle(DeletePostCommand command, CancellationToken ct)
        {

            Post post = await _posts.GetAsync(command.PostId, ct) ?? throw new Exception("Post not found");

            if (post.AuthorProfileId != command.ProfileId) { throw new Exception("Cannot Delete post of another profile"); }
            if (post.UserId != command.UserId) { throw new Exception("Cannot Delete post of another user"); }

            await _posts.Delete(post, ct);
            await _uow.SaveChangesAsync(ct);

        }

    }
}
