using MediatR;
using migApp.Shared.Results;

namespace migApp.Shared.Application.Messaging;

public interface ICommandHandler<TCommand> : IRequestHandler<TCommand, Result>
    where TCommand : ICommand;

public interface ICommandHandler<TCommand, T> : IRequestHandler<TCommand, Result<T>>
    where TCommand : ICommand<T>;

public interface IQueryHandler<TQuery, T> : IRequestHandler<TQuery, Result<T>>
    where TQuery : IQuery<T>;

public interface IIntegrationCommandHandler<TCommand> : IRequestHandler<TCommand>
    where TCommand : IIntegrationCommand;