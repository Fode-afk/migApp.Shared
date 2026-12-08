namespace migApp.Shared.Telemetry;

public interface IHandlerMetrics
{
    void RecordHandlerDuration(double milliseconds, string handler, string kind);
    void RecordHandlerError(string handler, string kind);
}