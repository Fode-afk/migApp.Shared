using System.Linq;

namespace migApp.Shared.Validation;

public static class FieldNames
{
    public static string ToCamelPath(string path) =>
        string.Join('.', path.Split('.').Select(s =>
            s.Length == 0 ? s : char.ToLowerInvariant(s[0]) + s[1..]));
}