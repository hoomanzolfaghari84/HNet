using HNet.Domain.Contracts;
using HNet.Social.Application.Abstractions;
using HNet.Social.Domain.Models.Profiles;
using System;
using System.Collections.Generic;
using System.Text;

namespace HNet.Social.Application.Profiles.Handlers
{
    public class DeleteProfileHandler
    {
        private readonly IProfileRepository _profiles;
        private readonly IUnitOfWork _uow;

        public DeleteProfileHandler(IProfileRepository profiles, IUnitOfWork uow)
        {
            _profiles = profiles;
            _uow = uow;
        }

        public async Task Handle(DeleteProfileCommand command, CancellationToken ct)
        {
            Profile p = (await _profiles.GetAllAsync(command.ProfileId, command.UserId, ct)!).FirstOrDefault() 
                ?? throw new Exception("a profile for this user was not found");

            await _profiles.DeleteProfile(p, ct);
        }

    }
}
