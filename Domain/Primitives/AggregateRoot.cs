using System;
using System.Collections.Generic;

namespace migApp.Shared.Domain.Primitives;

public abstract class AggregateRoot(Guid id) : Entity(id), IAggregateRoot
{
    private readonly List<IDomainEvent> _domainEvents = [];
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents;

    public void ClearDomainEvents() => _domainEvents.Clear();
    protected void RaiseDomainEvent(IDomainEvent domainEvent) => _domainEvents.Add(domainEvent);
}