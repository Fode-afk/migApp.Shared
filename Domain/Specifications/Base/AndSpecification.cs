using migApp.Shared.Results;

namespace migApp.Shared.Domain.Specifications.Base;

internal sealed class AndSpecification<T>(
    ISpecification<T> left,
    ISpecification<T> right) : Specification<T>
{
    public override Result IsSatisfiedBy(T candidate)
    {
        var leftResult = left.IsSatisfiedBy(candidate);
        if (leftResult.IsFailure)
            return leftResult;

        var rightResult = right.IsSatisfiedBy(candidate);
        if (rightResult.IsFailure)
            return rightResult;

        return Result.Ok();
    }
}