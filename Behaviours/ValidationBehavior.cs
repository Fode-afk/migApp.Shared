using FluentValidation;
using MediatR;
using migApp.Shared.Domain.Errors;
using migApp.Shared.Results;
using migApp.Shared.Validation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using static migApp.Shared.Results.ErrorMetadataKeys;

namespace migApp.Shared.Behaviours;

public sealed class ValidationBehavior<TRequest, TResponse>(
    IEnumerable<IValidator<TRequest>> validators) : IPipelineBehavior<TRequest, TResponse>
    where TResponse : Result
{
    private static readonly Dictionary<string, string> MetadataKeyMap = new()
    {
        ["MinLength"] = Min,
        ["MaxLength"] = Max,
        ["From"] = Min,
        ["To"] = Max,
        ["ComparisonValue"] = Limit
    };

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (!validators.Any())
            return await next(cancellationToken);

        var validationResults = await Task.WhenAll(
            validators.Select(v => v.ValidateAsync(request, cancellationToken)));

        var failures = validationResults
            .SelectMany(r => r.Errors)
            .Where(f => f is not null)
            .Select(ToValidationFailure)
            .ToList();

        if (failures.Count == 0)
            return await next(cancellationToken);

        var error = Error.Validation(CommonErrorCodes.ValidationFailed, failures);

        return FailureFactory.Create(error);
    }

    private static ValidationFailure ToValidationFailure(FluentValidation.Results.ValidationFailure failure)
    {
        Dictionary<string, object>? metadata = null;

        if (failure.FormattedMessagePlaceholderValues is { } placeholders)
        {
            foreach (var (key, value) in placeholders)
            {
                if (!MetadataKeyMap.TryGetValue(key, out var mappedKey))
                    continue;

                if (key == "MinLength" && value is 0)
                    continue;

                (metadata ??= [])[mappedKey] = value;
            }
        }

        return new ValidationFailure(
            FieldNames.ToCamelPath(failure.PropertyName),
            failure.ErrorCode,
            metadata);
    }

    private static class FailureFactory
    {
        public static readonly Func<Error, TResponse> Create = Build();

        private static Func<Error, TResponse> Build()
        {
            var method = typeof(TResponse).GetMethod(
                nameof(Result.Fail),
                BindingFlags.Public | BindingFlags.Static,
                [typeof(Error)])
                ?? throw new InvalidOperationException(
                    $"{typeof(TResponse).Name} has no public static Fail(Error).");

            return method.CreateDelegate<Func<Error, TResponse>>();
        }
    }
}