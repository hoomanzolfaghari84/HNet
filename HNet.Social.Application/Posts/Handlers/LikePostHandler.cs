using HNet.Social.Domain.Contracts;
using HNet.Social.Domain.Models.Posts.ValueObjects;
using HNet.Social.Application.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace HNet.Social.Application.Posts.Handlers
{
    public class LikePostHandler
    {
        private readonly IPostRepository _posts;
        private readonly IUnitOfWork _uow;
        private readonly IEventDispatcher _events;

        public LikePostHandler(
            IPostRepository posts,
            IUnitOfWork uow,
            IEventDispatcher events)
        {
            _posts = posts;
            _uow = uow;
            _events = events;
        }

        public async Task Handle(LikePostCommand command, CancellationToken ct)
        {
            var post = await _posts.GetAsync(command.PostId, ct)
                       ?? throw new Exception("Post not found");

            post.Like(command.LikerProfileId);

            await _uow.SaveChangesAsync(ct);
            await _events.DispatchAsync(post.DomainEvents, ct);

            post.ClearEvents();
        }
    }
}
