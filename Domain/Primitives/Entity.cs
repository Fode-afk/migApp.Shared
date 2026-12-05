using System;

namespace migApp.Shared.Domain.Primitives;

public abstract class Entity(Guid id) : IEntity, IEquatable<Entity>
{
    public Guid Id { get; private init; } = id;

    public bool Equals(Entity? other) =>
        other is not null
        && (ReferenceEquals(this, other)
            || (other.GetType() == GetType() && Id == other.Id));

    public override bool Equals(object? obj) => obj is Entity other && Equals(other);

    public static bool operator ==(Entity? left, Entity? right) =>
        left is null ? right is null : left.Equals(right);

    public static bool operator !=(Entity? left, Entity? right) => !(left == right);

    public override int GetHashCode() => Id.GetHashCode();
}