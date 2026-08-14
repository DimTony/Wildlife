using MediatR;

namespace Application.Interfaces;

public interface ICommand<TResponse>
    : IRequest<TResponse>
{
}

public interface IAuditableCommand
{
    string? EntityName { get; }
    string? EntityId { get; }
}