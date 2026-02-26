using HNet.Domain.Models.Profiles;
using System;
using System.Collections.Generic;
using System.Text;

namespace HNet.Domain.Contracts
{
    public interface IProfileRepository
    {
        Task<Profile?> GetAsync(Guid id, CancellationToken ct = default);
        Task AddAsync(Profile profile, CancellationToken ct = default);
        Task SaveChangesAsync(CancellationToken ct = default);
    }
}
