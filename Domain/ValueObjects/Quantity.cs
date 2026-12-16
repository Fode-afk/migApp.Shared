using migApp.Shared.Domain.Errors;
using migApp.Shared.Results;
using System;

namespace migApp.Shared.Domain.ValueObjects;

public sealed record Quantity : IComparable<Quantity>
{
    public static readonly Quantity Zero = new(0);

    public int Value { get; }
    private Quantity(int value) => Value = value;

    public static Result<Quantity> Create(int value) =>
        value < 0 ?
            QuantityErrors.Negative() :
            new Quantity(value);

    public static Quantity operator +(Quantity left, Quantity right) => CreateOrThrow(left.Value + right.Value);
    public static Quantity operator -(Quantity left, Quantity right) => CreateOrThrow(left.Value - right.Value);

    public static bool operator >(Quantity left, Quantity right) => left.CompareTo(right) > 0;
    public static bool operator <(Quantity left, Quantity right) => left.CompareTo(right) < 0;
    public static bool operator >=(Quantity left, Quantity right) => left.CompareTo(right) >= 0;
    public static bool operator <=(Quantity left, Quantity right) => left.CompareTo(right) <= 0;

    public int CompareTo(Quantity? other)
    {
        if (other is null)
            return 1;

        return Value.CompareTo(other.Value);
    }

    public override string ToString() => Value.ToString();

    private static Quantity CreateOrThrow(int value)
    {
        var result = Create(value);
        return result.IsSuccess
            ? result.Value
            : throw new InvalidOperationException(result.Error.Code);
    }
}