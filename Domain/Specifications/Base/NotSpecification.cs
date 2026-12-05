using migApp.Shared.Results;

namespace migApp.Shared.Domain.Specifications.Base;

public sealed class NotSpecification<T>(ISpecification<T> inner) : Specification<T>
{
    public override Result IsSatisfiedBy(T candidate)
    {
        var result = inner.IsSatisfiedBy(candidate);

        return result.IsSuccess
            ? Error.InvalidArgument("NOT_SPEC_FAILED",
                "The specified condition is not satisfied.")
            : Result.Ok();
    }
}