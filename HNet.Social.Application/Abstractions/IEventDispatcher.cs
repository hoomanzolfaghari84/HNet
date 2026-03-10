using HNet.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace HNet.Social.Application.Abstractions
{
    public interface IEventDispatcher
    {
        Task DispatchAsync(IEnumerable<DomainEvent> events, CancellationToken ct = default);
    }
}
