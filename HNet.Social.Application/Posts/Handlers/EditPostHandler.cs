using HNet.Social.Domain.Contracts;
using HNet.Social.Domain.Models.Posts.ValueObjects;
using HNet.Social.Application.Abstractions;

namespace HNet.Social.Application.Posts.Handlers
{
    public sealed class EditPostHandler
    {
        private readonly IPostRepository _posts;
        private readonly IUnitOfWork _uow;
        private readonly IEventDispatcher _events;

        public EditPostHandler(
            IPostRepository posts,
            IUnitOfWork uow,
            IEventDispatcher events)
        {
            _posts = posts;
            _uow = uow;
            _events = events;
        }

        public async Task Handle(EditPostCommand command, CancellationToken ct)
        {
            
            var post = await _posts.GetAsync(command.PostId, ct)
                       ?? throw new Exception("Post not found");

            if (post.UserId != command.UserId) throw new Exception("Cannot edit post from another user");

            if (post.AuthorProfileId != command.ProfileId) throw new Exception("Cannot edit post from another profile");

            post.Edit(new PostContent(command.Text));

            await _uow.SaveChangesAsync(ct);
            await _events.DispatchAsync(post.DomainEvents, ct);

            post.ClearEvents();
        }

        
    }


}
