using HNet.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace HNet.Social.Domain.Models.Profiles
{
    public sealed record FollowRequested(Guid TargetProfileId, Guid FollowerProfileId, DateTime OccurredAt)
    : DomainEvent(OccurredAt);

    public sealed record FollowAccepted(Guid TargetProfileId, Guid FollowerProfileId, DateTime OccurredAt)
        : DomainEvent(OccurredAt);
}
