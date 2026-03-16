using HNet.Domain.Contracts;
using HNet.Social.Application.Abstractions;
using HNet.Social.Domain.Models.Profiles;
using System;
using System.Collections.Generic;
using System.Text;

namespace HNet.Social.Application.Profiles.Handlers
{
    public class UpdateProfileHandler
    {

        private readonly IProfileRepository _profiles;
        private readonly IUnitOfWork _uow;

        public UpdateProfileHandler(IProfileRepository profiles, IUnitOfWork uow)
        {
            _profiles = profiles;
            _uow = uow;
        }

        public async Task<Guid> Handle(UpdateProfileCommand cmd, CancellationToken ct)
        {
            Profile profile = await _profiles.GetAsync(cmd.profileId, ct) ?? throw new Exception("Profile not found");

            if (profile.UserId != cmd.UserId) throw new Exception("This user is not allowed to edit this profile");

            profile.SetPrivacySettings(cmd.IsPrivate);
            profile.SetDescription(cmd.Description);
            profile.SetProfileName(cmd.ProfileName);

            await _profiles.UpdateProfile(profile, ct);
            await _uow.SaveChangesAsync(ct);

            return profile.Id;
        }

    }

}
