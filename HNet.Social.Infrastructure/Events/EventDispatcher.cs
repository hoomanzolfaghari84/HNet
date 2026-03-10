using HNet.Domain.Models;
using HNet.Social.Application.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace HNet.Social.Infrastructure.Events
{
    public sealed class InMemoryEventDispatcher : IEventDispatcher
    {
        public Task DispatchAsync(IEnumerable<DomainEvent> events, CancellationToken ct = default)
        {
            foreach (var e in events)
            {
                Console.WriteLine($"Domain event: {e.GetType().Name}");
            }

            return Task.CompletedTask;
        }
    }
}
