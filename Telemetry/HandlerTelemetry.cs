using System.Diagnostics;

namespace migApp.Shared.Telemetry;

public static class HandlerTelemetry
{
    public const string SourceName = "MigApp.Handlers";
    public static readonly ActivitySource Source = new(SourceName);
}