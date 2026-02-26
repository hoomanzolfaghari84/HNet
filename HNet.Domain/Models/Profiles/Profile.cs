using HNet.Domain.Exceptions;
using HNet.Domain.Models.Profiles.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace HNet.Domain.Models.Profiles
{
    
    public class Profile : AggregateRoot<Guid>
    {
        private readonly List<FollowRelation> _followers = new();
        private readonly List<Guid> _pendingRequests = new();

        public Guid UserId { get; private set; }
        public PrivacySettings Privacy { get; private set; }
        public string? Description { get; private set; }

        public IReadOnlyCollection<FollowRelation> Followers => _followers;

        private Profile() { } // EF

        public Profile(Guid profileId, Guid userId, PrivacySettings privacy)
        {
            Id = profileId;
            UserId = userId;
            Privacy = privacy;
        }

        public void RequestFollow(Guid followerProfileId)
        {
            if (_followers.Any(f => f.FollowerProfileId == followerProfileId))
                throw new DomainException("Already following");

            if (Privacy.IsPrivate)
            {
                _pendingRequests.Add(followerProfileId);
                AddDomainEvent(new FollowRequested(Id, followerProfileId, DateTime.UtcNow));
            }
            else
            {
                var relation = new FollowRelation(followerProfileId, Id);
                _followers.Add(relation);
                AddDomainEvent(new FollowAccepted(Id, followerProfileId, DateTime.UtcNow));
            }
        }

        public void ApproveFollow(Guid followerProfileId)
        {
            if (!_pendingRequests.Remove(followerProfileId))
                throw new DomainException("No such follow request");

            var relation = new FollowRelation(followerProfileId, Id);
            _followers.Add(relation);

            AddDomainEvent(new FollowAccepted(Id, followerProfileId, DateTime.UtcNow));
        }
    }
}
