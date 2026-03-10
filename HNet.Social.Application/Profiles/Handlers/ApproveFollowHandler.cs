using HNet.Domain.Contracts;
using HNet.Social.Application.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace HNet.Social.Application.Profiles.Handlers
{

    public sealed class ApproveFollowHandler
    {
        private readonly IProfileRepository _profiles;
        private readonly IUnitOfWork _uow;
        private readonly IEventDispatcher _events;

        public ApproveFollowHandler(
            IProfileRepository profiles,
            IUnitOfWork uow,
            IEventDispatcher events)
        {
            _profiles = profiles;
            _uow = uow;
            _events = events;
        }

        public async Task Handle(ApproveFollowCommand command, CancellationToken ct)
        {
            var profile = await _profiles.GetAsync(command.TargetProfileId, ct)
                          ?? throw new Exception("Profile not found");

            profile.ApproveFollow(command.FollowerProfileId);

            await _uow.SaveChangesAsync(ct);
            await _events.DispatchAsync(profile.DomainEvents, ct);

            profile.ClearEvents();
        }
    }

}
