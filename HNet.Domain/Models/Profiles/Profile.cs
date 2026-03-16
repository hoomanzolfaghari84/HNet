using HNet.Domain.Exceptions;
using HNet.Domain.Models;
using HNet.Social.Domain.Models.Profiles.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace HNet.Social.Domain.Models.Profiles
{
    
    public class Profile : AggregateRoot<Guid>
    {
        private readonly List<FollowRelation> _followers = [];
        private readonly List<Guid> _pendingRequests = [];

        public Guid UserId { get; private set; } // This is the user's identity id, who can have different profiles
        public string ProfileName {  get; private set; }
        public PrivacySettings Privacy { get; private set; }
        public string? Description { get; private set; } // why private set ??

        public IReadOnlyCollection<FollowRelation> Followers => _followers;

        private Profile() { } // EF

        public Profile(Guid profileId, Guid userId, string profileName, PrivacySettings privacy, string? description = null)
        {
            Id = profileId;
            UserId = userId;
            SetProfileName(profileName);
            Privacy = privacy;
            Description = description;
        }

        public void RequestFollow(Guid followerProfileId) // when another profile is requesting to follow this profile
        {
            if (_followers.Any(f => f.FollowerId == followerProfileId))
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

        public void SetDescription(string? description)
        {
            Description = description;
        }

        public void SetPrivacySettings(bool isPrivate)
        {
            Privacy = new PrivacySettings(isPrivate);
        }

        public void SetProfileName(string profileName)
        {
            if (string.IsNullOrEmpty(profileName)) throw new DomainException("ProfileName cannot be empty or null");
            ProfileName = profileName;
        }
    }
}
