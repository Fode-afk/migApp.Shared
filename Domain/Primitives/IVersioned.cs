namespace migApp.Shared.Domain.Primitives;

public interface IVersioned
{
    long Version { get; }
}