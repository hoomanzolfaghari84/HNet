using HNet.Domain.Exceptions;

namespace HNet.Social.Domain.Models.Profiles.ValueObjects
{
    public sealed record FollowRelation(Guid FollowerId, Guid FollowingId, DateTime CreatedAt)
    {
        public FollowRelation(Guid followerId, Guid followingId) : this(followerId, followingId, DateTime.UtcNow)
        {
            if (followerId == followingId)
                throw new DomainException("User cannot follow themselves.");
        }
    }

}
