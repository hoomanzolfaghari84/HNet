using HNet.Social.Domain.Contracts;
using HNet.Social.Domain.Models.Posts;
using HNet.Social.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace HNet.Social.Infrastructure.Repositories
{
    public sealed class PostRepository : IPostRepository
    {
        private readonly ApplicationDbContext _db;

        public PostRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public Task<Post?> GetAsync(Guid id, CancellationToken ct = default)
            => _db.Posts.FirstOrDefaultAsync(x => x.Id == id, ct);

        public Task AddAsync(Post post, CancellationToken ct = default)
        {
            _db.Posts.Add(post); // TODO: db should check that the profile Id belongs to the userId.
            return Task.CompletedTask;
        }

        public Task SaveChangesAsync(CancellationToken ct = default)
            => _db.SaveChangesAsync(ct);

        public Task<List<Post>> GetAllAsync(Guid? profileId, Guid? userId = null, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task Delete(Post post, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task Delete(Guid id, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }
    }
}
