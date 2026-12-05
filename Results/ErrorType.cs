namespace migApp.Shared.Results;

public enum ErrorType
{
    None,
    NotFound,
    InvalidArgument,
    AlreadyExists,
    Unauthenticated,
    PermissionDenied,
    Unavailable,
    FailedPrecondition,
    Timeout,
    Aborted,
    Internal
}