using HNet.Social.Domain.Models.Posts;
using System;
using System.Collections.Generic;
using System.Text;

namespace HNet.Social.Domain.Contracts
{
    public interface IPostRepository
    {
        Task<Post?> GetAsync(Guid id, CancellationToken ct = default);
        Task<List<Post>> GetAllAsync(Guid? profileId, Guid? userId =null, CancellationToken ct = default);
        Task AddAsync(Post post, CancellationToken ct = default);
        Task Delete(Post post, CancellationToken ct = default);
        Task Delete(Guid id, CancellationToken ct = default);
        Task SaveChangesAsync(CancellationToken ct = default);
    }
}
