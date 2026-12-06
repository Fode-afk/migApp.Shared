using migApp.Shared.Validation;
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
}
