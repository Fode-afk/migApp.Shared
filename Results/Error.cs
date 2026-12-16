using migApp.Shared.Validation;
using System;
using System.Collections;
using System.Collections.Generic;

namespace migApp.Shared.Results;

public sealed record Error
{
    public const string ValidationErrorsKey = "Errors";

    internal Error(
        string code,
        string message,
        ErrorType type,
        IReadOnlyDictionary<string, object> metadata = null)
    {
        Code = code;
        Message = message;
        Type = type;
        Metadata = metadata ?? EmptyMetadata;
    }

    public string Code { get; }
    public string Message { get; }
    public ErrorType Type { get; }
    public IReadOnlyDictionary<string, object> Metadata { get; }
    private static readonly IReadOnlyDictionary<string, object> EmptyMetadata =
        new Dictionary<string, object>();


    public static readonly Error None = new(string.Empty, string.Empty, ErrorType.None);

    public static Error Validation(
        string code,
        IReadOnlyCollection<ValidationFailure> failures) =>
        new(code, "Invalid argument", ErrorType.InvalidArgument,
            new Dictionary<string, object> { [ValidationErrorsKey] = failures });

    public static Error NotFound(string code, string message) =>
        new(code, message, ErrorType.NotFound);

    public static Error InvalidArgument(
        string code, 
        string message,
        IReadOnlyDictionary<string, object> metadata = null) =>
        new(code, message, ErrorType.InvalidArgument, metadata);

    public static Error AlreadyExists(string code, string message) =>
        new(code, message, ErrorType.AlreadyExists);

    public static Error Unauthenticated(string code, string message) =>
        new(code, message, ErrorType.Unauthenticated);

    public static Error PermissionDenied(string code, string message) =>
        new(code, message, ErrorType.PermissionDenied);

    public static Error Unavailable(string code, string message) =>
        new(code, message, ErrorType.Unavailable);

    public static Error FailedPrecondition(
        string code, 
        string message, 
        IReadOnlyDictionary<string, object> metadata = null) =>
        new(code, message, ErrorType.FailedPrecondition, metadata);

    public static Error Timeout(string code, string message) =>
        new(code, message, ErrorType.Timeout);

    public static Error Aborted(string code, string message) =>
        new(code, message, ErrorType.Aborted);

    public static Error Internal(string code, string message) =>
        new(code, message, ErrorType.Internal);

    public bool Equals(Error other)
    {
        if (other is null) 
            return false;

        if (ReferenceEquals(this, other))
            return true;

        return Code == other.Code
            && Message == other.Message
            && Type == other.Type
            && MetadataEquals(Metadata, other.Metadata);
    }

    public override int GetHashCode()
    {
        var metadataHash = 0;
        foreach (var (key, value) in Metadata)
            metadataHash += HashCode.Combine(key, ValueHash(value));

        return HashCode.Combine(Code, Message, Type, metadataHash);
    }

    private static bool MetadataEquals(
        IReadOnlyDictionary<string, object> left,
        IReadOnlyDictionary<string, object> right)
    {
        if (ReferenceEquals(left, right))
            return true;

        if (left.Count != right.Count)
            return false;

        foreach (var (key, value) in left)
            if (!right.TryGetValue(key, out var otherValue) || !ValueEquals(value, otherValue))
                return false;

        return true;
    }

    private static bool ValueEquals(object left, object right)
    {
        if (Equals(left, right))
            return true;

        if (left is string || right is string)
            return false;

        if (left is IEnumerable leftItems && right is IEnumerable rightItems)
        {
            var l = leftItems.GetEnumerator();
            var r = rightItems.GetEnumerator();

            while (true)
            {
                var hasLeft = l.MoveNext();
                var hasRight = r.MoveNext();

                if (hasLeft != hasRight)
                    return false;

                if (!hasLeft) 
                    return true;

                if (!ValueEquals(l.Current, r.Current)) 
                    return false;
            }
        }

        return false;
    }

    private static int ValueHash(object value)
    {
        if (value is null)
            return 0;

        if (value is string) 
            return value.GetHashCode();

        if (value is IEnumerable items)
        {
            var hash = new HashCode();
            foreach (var item in items)
                hash.Add(ValueHash(item));

            return hash.ToHashCode();
        }

        return value.GetHashCode();
    }
}
