using migApp.Shared.Results;
using System;

namespace migApp.Shared.Domain.Specifications.Base;

internal sealed class LambdaSpecification<T>(
    Func<T, bool> predicate,
    Error error) : Specification<T>
{
    public override Result IsSatisfiedBy(T ctx) => predicate(ctx) ? Result.Ok() : error;
}