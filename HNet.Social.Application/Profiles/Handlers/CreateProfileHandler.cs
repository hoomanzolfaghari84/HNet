using HNet.Domain.Contracts;
using HNet.Social.Domain.Models.Profiles;
using HNet.Social.Domain.Models.Profiles.ValueObjects;
using HNet.Social.Application.Abstractions;

namespace HNet.Social.Application.Profiles.Handlers
{
    public sealed class CreateProfileHandler
    {
        private readonly IProfileRepository _profiles;
        private readonly IUnitOfWork _uow;

        public CreateProfileHandler(IProfileRepository profiles, IUnitOfWork uow)
        {
            _profiles = profiles;
            _uow = uow;
        }

        public async Task<Guid> Handle(CreateProfileCommand cmd, CancellationToken ct) 
        {
            // NOTE: We defer checking for uniqueness of ProfileName to the db to reduce db calls and increase efficiency.

            var profile = new Profile(
                Guid.NewGuid(),
                cmd.UserId,
                cmd.ProfileName,
                new PrivacySettings(cmd.IsPrivate),
                cmd.Description
                );

            await _profiles.AddAsync(profile, ct);
            await _uow.SaveChangesAsync(ct);

            return profile.Id;
        }
    }

}
