using HNet.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace HNet.Social.Domain.Models.Posts
{
    public sealed record PostCreated(Guid PostId, DateTime OccurredAt)
    : DomainEvent(OccurredAt);

    public sealed record PostEdited(Guid PostId, DateTime OccurredAt)
        : DomainEvent(OccurredAt);
}
