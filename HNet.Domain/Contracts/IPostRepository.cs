using HNet.Domain.Models.Posts;
using System;
using System.Collections.Generic;
using System.Text;

namespace HNet.Domain.Contracts
{
    public interface IPostRepository
    {
        Task<Post?> GetAsync(Guid id, CancellationToken ct = default);
        Task AddAsync(Post post, CancellationToken ct = default);
        Task SaveChangesAsync(CancellationToken ct = default);
    }
}
