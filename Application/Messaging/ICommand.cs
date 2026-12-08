using MediatR;
using migApp.Shared.Results;

namespace migApp.Shared.Application.Messaging;

public interface ICommandBase;
public interface ICommand : IRequest<Result>, ICommandBase;
public interface ICommand<T> : IRequest<Result<T>>, ICommandBase;