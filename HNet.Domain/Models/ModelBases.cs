using System;
using System.Collections.Generic;
using System.Text;

namespace HNet.Domain.Models
{
    public abstract class AggregateRoot<TId> : Entity<TId>
    {
        private readonly List<DomainEvent> _events = new();
        public IReadOnlyCollection<DomainEvent> DomainEvents => _events;

        protected void AddDomainEvent(DomainEvent e) => _events.Add(e);
        public void ClearEvents() => _events.Clear();
    }

    public abstract class Entity<TId>
    {
        public TId Id { get; protected set; } = default!;
    }

    public abstract record DomainEvent(DateTime OccurredAt);
}
