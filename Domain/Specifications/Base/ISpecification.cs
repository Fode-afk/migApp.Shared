using migApp.Shared.Results;

namespace migApp.Shared.Domain.Specifications.Base;

public interface ISpecification<T>
{
    Result IsSatisfiedBy(T candidate);
}