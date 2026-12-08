using migApp.Shared.Domain.Errors;
using migApp.Shared.Results;
using System.Collections.Generic;

namespace migApp.Shared.Validation;

public sealed class ValidationCollector
{
    private readonly List<ValidationFailure> _failures = [];

    public bool HasErrors => _failures.Count > 0;
    public int Count => _failures.Count;

    public void Add(string field, Error error) =>
        _failures.Add(new ValidationFailure(
            FieldNames.ToCamelPath(field),
            error.Code,
            error.Metadata.Count > 0 ? error.Metadata : null));

    public T? Validate<T>(string field, Result<T> result) where T : class
    {
        if (result.IsSuccess)
            return result.Value;

        Add(field, result.Error);
        return null;
    }

    public Error ToError() => Error.Validation(CommonErrorCodes.ValidationFailed, _failures);
}