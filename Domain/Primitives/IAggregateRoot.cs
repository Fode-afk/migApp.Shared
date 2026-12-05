using System.Collections.Generic;

namespace migApp.Shared.Domain.Primitives;

public interface IAggregateRoot : IEntity
{
    IReadOnlyCollection<IDomainEvent> DomainEvents { get; }

    void ClearDomainEvents();
}