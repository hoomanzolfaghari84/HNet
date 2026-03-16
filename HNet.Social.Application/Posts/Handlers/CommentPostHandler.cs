using HNet.Social.Domain.Contracts;
using HNet.Social.Application.Abstractions;
using HNet.Social.Domain.Models.Posts.Entities;
using HNet.Social.Domain.Models.Posts.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace HNet.Social.Application.Posts.Handlers
{
    public class CommentPostHandler
    {
        private readonly IPostRepository _posts;
        private readonly IUnitOfWork _uow;
        private readonly IEventDispatcher _events;

        public CommentPostHandler(
            IPostRepository posts,
            IUnitOfWork uow,
            IEventDispatcher events)
        {
            _posts = posts;
            _uow = uow;
            _events = events;
        }

        public async Task<Guid> Handle(CommentPostCommand command, CancellationToken ct)
        {
            var post = await _posts.GetAsync(command.PostId, ct)
                       ?? throw new Exception("Post not found");

            var comment = new Comment(command.CommenterProfileId,
                        new PostContent(command.CommentText));

            post.AddComment(comment);

            await _uow.SaveChangesAsync(ct);
            await _events.DispatchAsync(post.DomainEvents, ct);

            post.ClearEvents();

            return comment.Id;
        }
    }
}
