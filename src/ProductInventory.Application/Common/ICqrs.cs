namespace ProductInventory.Application.Common;

/// <summary>
/// Marker interface for a CQRS write command returning <typeparamref name="TResponse"/>.
/// </summary>
public interface ICommand<TResponse>
{
}

/// <summary>
/// Handles a CQRS command without relying on external mediator frameworks.
/// </summary>
public interface ICommandHandler<in TCommand, TResponse>
    where TCommand : ICommand<TResponse>
{
    Task<TResponse> HandleAsync(TCommand command, CancellationToken cancellationToken = default);
}

/// <summary>
/// Marker interface for a CQRS read query returning <typeparamref name="TResponse"/>.
/// </summary>
public interface IQuery<TResponse>
{
}

/// <summary>
/// Handles a CQRS query without relying on external mediator frameworks.
/// </summary>
public interface IQueryHandler<in TQuery, TResponse>
    where TQuery : IQuery<TResponse>
{
    Task<TResponse> HandleAsync(TQuery query, CancellationToken cancellationToken = default);
}
