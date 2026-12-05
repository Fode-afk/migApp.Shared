using System;

namespace migApp.Shared.Domain.Primitives;

public interface IEntity
{
    Guid Id { get; }
}