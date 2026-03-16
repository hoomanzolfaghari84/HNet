using HNet.Social.Domain.Models.Profiles;
using System;
using System.Collections.Generic;
using System.Text;

namespace HNet.Domain.Contracts
{
    public interface IProfileRepository
    {
        // Read
        Task<Profile?> GetAsync(Guid id, CancellationToken ct = default);
        Task<Profile?> GetAsync(string profileName, CancellationToken ct = default);
        Task<List<Profile>> GetAllAsync(Guid? profileId = null, Guid? userId = null, CancellationToken ct = default);

        // Write
        Task AddAsync(Profile profile, CancellationToken ct = default);
        Task SaveChangesAsync(CancellationToken ct = default);
        Task DeleteProfile(Guid userId, Guid profileId, CancellationToken ct = default);
        Task DeleteProfile(Profile profile, CancellationToken ct = default);
        Task UpdateProfile(Profile profile, CancellationToken ct = default);

    }
}
