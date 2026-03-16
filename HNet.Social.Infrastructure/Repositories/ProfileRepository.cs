using HNet.Domain.Contracts;
using HNet.Social.Domain.Models.Profiles;
using HNet.Social.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace HNet.Social.Infrastructure.Repositories
{
    public sealed class ProfileRepository : IProfileRepository
    {
        private readonly ApplicationDbContext _db;

        public ProfileRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public Task<Profile?> GetAsync(Guid id, CancellationToken ct = default)
            => _db.Profiles.FirstOrDefaultAsync(x => x.Id == id, ct);

        public Task<Profile?> GetAsync(string profileName, CancellationToken ct = default)
        => _db.Profiles.FirstOrDefaultAsync(x => x.ProfileName == profileName, ct);
        public Task<List<Profile>> GetAllAsync(Guid? profileId, Guid? userId, CancellationToken ct)
        {

            var p = _db.Profiles;

            if (profileId == null)
            {
                p.All(p => p.Id == profileId);
            }

            if (userId == null)
            {
                p.All(p=> p.UserId == userId);
            }

            return p.ToListAsync(ct);
        }

        public Task AddAsync(Profile profile, CancellationToken ct = default)
        {
            _db.Profiles.Add(profile);
            return Task.CompletedTask;
        }

        public Task SaveChangesAsync(CancellationToken ct = default)
            => _db.SaveChangesAsync(ct);

        public Task DeleteProfile(Guid userId, Guid profileId, CancellationToken ct = default)
        {

            Profile? profile = _db.Profiles.First(p => p.Id == profileId && p.UserId == profileId);

            if(profile == null) throw new Exception("Profile not found for this user");

            _db.Profiles.Remove(profile);
            return Task.CompletedTask;
        }

        public Task DeleteProfile(Profile profile, CancellationToken ct = default)
        {
            _db.Profiles.Remove(profile);
            return Task.CompletedTask;
        }

        public Task UpdateProfile(Profile profile, CancellationToken ct = default)
        {
            _db.Profiles.Update(profile);
            return Task.CompletedTask;
        }

        
    }
}
