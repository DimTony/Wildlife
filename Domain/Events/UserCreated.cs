using Domain.Common;
using MediatR;

namespace Domain.Events;

public sealed record UserCreatedEvent(
    Guid UserId,
    string Email,
    string FirstName)
    : IDomainEvent, INotification
{
    public DateTime OccurredOn { get; } =
        DateTime.UtcNow;
}