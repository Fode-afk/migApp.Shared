using System.Collections.Generic;

namespace migApp.Shared.Validation;

public sealed record ValidationFailure(
    string Field,
    string Code,
    IReadOnlyDictionary<string, object>? Metadata = null);