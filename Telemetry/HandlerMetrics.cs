using System.Collections.Generic;
using System.Diagnostics.Metrics;

namespace migApp.Shared.Telemetry;

public sealed class HandlerMetrics : IHandlerMetrics
{
    public const string MeterName = "MigApp.Handlers";

    private readonly Histogram<double> _duration;
    private readonly Counter<long> _errors;

    public HandlerMetrics(IMeterFactory meterFactory)
    {
        var meter = meterFactory.Create(MeterName);
        _duration = meter.CreateHistogram<double>("handler.duration", unit: "ms");
        _errors = meter.CreateCounter<long>("handler.errors");
    }

    public void RecordHandlerDuration(double milliseconds, string handler, string kind) =>
        _duration.Record(milliseconds,
            new KeyValuePair<string, object?>("handler", handler),
            new KeyValuePair<string, object?>("kind", kind));

    public void RecordHandlerError(string handler, string kind) =>
        _errors.Add(1,
            new KeyValuePair<string, object?>("handler", handler),
            new KeyValuePair<string, object?>("kind", kind));
}