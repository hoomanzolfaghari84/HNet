using System;
using System.Collections.Generic;
using System.Text;

namespace HNet.Social.Application.Abstractions
{
    public interface IUnitOfWork
    {
        Task SaveChangesAsync(CancellationToken ct = default);
    }
}
