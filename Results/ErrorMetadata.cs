using System.Collections.Generic;

namespace migApp.Shared.Results;

public static class ErrorMetadata
{
    public static IReadOnlyDictionary<string, object> Max(int max) =>
        new Dictionary<string, object> { [ErrorMetadataKeys.Max] = max };

    public static IReadOnlyDictionary<string, object> Min(int min) =>
        new Dictionary<string, object> { [ErrorMetadataKeys.Min] = min };

    public static IReadOnlyDictionary<string, object> Range(int min, int max) =>
        new Dictionary<string, object>
        {
            [ErrorMetadataKeys.Min] = min,
            [ErrorMetadataKeys.Max] = max
        };

    public static IReadOnlyDictionary<string, object> Limit(int limit) =>
        new Dictionary<string, object> { [ErrorMetadataKeys.Limit] = limit };

    public static IReadOnlyDictionary<string, object> Current(int current) =>
        new Dictionary<string, object> { [ErrorMetadataKeys.Current] = current };
}