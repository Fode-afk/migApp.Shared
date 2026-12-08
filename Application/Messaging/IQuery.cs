using MediatR;
using migApp.Shared.Results;

namespace migApp.Shared.Application.Messaging;

public interface IQueryBase;
public interface IQuery<T> : IRequest<Result<T>>, IQueryBase;