using MediatR;
using migApp.Shared.Application.Messaging;
using migApp.Shared.Domain.Exceptions;
using migApp.Shared.Results;
using migApp.Shared.Telemetry;
using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace migApp.Shared.Behaviours;

public sealed class TracingBehaviour<TRequest, TResponse>(IHandlerMetrics metrics) : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private static readonly string HandlerName = typeof(TRequest).Name;
    private static readonly string Kind = ResolveKind();
    private static readonly string SpanName = $"{Kind}.{HandlerName}";
    private static readonly bool ReturnsResult = typeof(Result).IsAssignableFrom(typeof(TResponse));

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        using var activity = HandlerTelemetry.Source.StartActivity(SpanName)
            ?.SetTag("handler", HandlerName);

        var start = Stopwatch.GetTimestamp();
        try
        {
            var response = await next(cancellationToken);

            if (ReturnsResult && response is Result { IsFailure: true } failed)
                RecordFailure(activity, failed.Error);

            return response;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            activity?.SetTag("cancelled", true);
            throw;
        }
        catch (Exception ex)
        {
            activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
            activity?.AddException(ex);

            if (ex is not IExpectedException)
                metrics.RecordHandlerError(HandlerName, Kind);

            throw;
        }
        finally
        {
            metrics.RecordHandlerDuration(
                Stopwatch.GetElapsedTime(start).TotalMilliseconds,
                HandlerName,
                Kind);
        }
    }

    private void RecordFailure(Activity? activity, Error error)
    {
        activity?.SetTag("error.code", error.Code);

        if (error.Type is ErrorType.Internal or ErrorType.Unavailable or ErrorType.Timeout)
        {
            activity?.SetStatus(ActivityStatusCode.Error, error.Code);
            metrics.RecordHandlerError(HandlerName, Kind);
        }
    }

    private static string ResolveKind() =>
        typeof(IIntegrationCommand).IsAssignableFrom(typeof(TRequest)) ? "integration"
            : typeof(IQueryBase).IsAssignableFrom(typeof(TRequest)) ? "query"
            : "command";
}