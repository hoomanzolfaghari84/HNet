using HNet.Domain.Contracts;
using HNet.Domain.Models.Posts;
using HNet.Domain.Models.Posts.ValueObjects;
using HNet.Social.Application.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace HNet.Social.Application.Posts.Handlers
{
    public sealed class CreatePostHandler
    {
        private readonly IPostRepository _posts;
        private readonly IUnitOfWork _uow;
        private readonly IEventDispatcher _events;

        public CreatePostHandler(
            IPostRepository posts,
            IUnitOfWork uow,
            IEventDispatcher events)
        {
            _posts = posts;
            _uow = uow;
            _events = events;
        }

        public async Task<Guid> Handle(CreatePostCommand command, CancellationToken ct)
        {
            var post = new Post(
                Guid.NewGuid(),
                command.UserId,
                command.AuthorProfileId,
                new PostContent(command.Text)
                );

            await _posts.AddAsync(post, ct);
            await _uow.SaveChangesAsync(ct);
            await _events.DispatchAsync(post.DomainEvents, ct);

            post.ClearEvents();
            return post.Id;
        }


    }

}
