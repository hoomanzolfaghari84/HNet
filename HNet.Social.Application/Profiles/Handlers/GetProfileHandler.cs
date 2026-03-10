using HNet.Domain.Contracts;
using HNet.Domain.Models.Profiles;
using HNet.Domain.Models.Profiles.ValueObjects;
using HNet.Social.Application.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace HNet.Social.Application.Profiles.Handlers
{
    public sealed class GetProfileHandler
    {
        private readonly IProfileRepository _profiles;

        public GetProfileHandler(IProfileRepository profiles)
        {
            _profiles = profiles;
        }

        public async Task<Profile?> Handle(GetProfileQuery query, CancellationToken ct)
        {
            return await _profiles.GetAsync(query.ProfileId, ct);
        }

        public async Task<Profile?> Handle(GetProfileByNameQuery query, CancellationToken ct)
        {
            return await _profiles.GetAsync(query.ProfileName, ct);
        }

        public async Task<List<Profile>> Handle(GetAllProfilesQuery query, CancellationToken ct)
        {
            return await _profiles.GetAllAsync(query.ProfileId, query.UserId, ct);
        }
    }
}
