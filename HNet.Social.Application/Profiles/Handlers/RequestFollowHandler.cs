using HNet.Domain.Contracts;
using HNet.Social.Application.Abstractions;

namespace HNet.Social.Application.Profiles.Handlers
{
    public sealed class RequestFollowHandler
    {
        private readonly IProfileRepository _profiles;
        private readonly IUnitOfWork _uow;
        private readonly IEventDispatcher _events;

        public RequestFollowHandler(
            IProfileRepository profiles,
            IUnitOfWork uow,
            IEventDispatcher events)
        {
            _profiles = profiles;
            _uow = uow;
            _events = events;
        }

        public async Task Handle(RequestFollowCommand command, CancellationToken ct)
        {
            var profile = await _profiles.GetAsync(command.TargetProfileId, ct)
                          ?? throw new Exception("Profile not found");

            profile.RequestFollow(command.FollowerProfileId);

            await _uow.SaveChangesAsync(ct);
            await _events.DispatchAsync(profile.DomainEvents, ct);

            profile.ClearEvents();
        }
    }

}
