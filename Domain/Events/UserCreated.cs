using Domain.Common;
using MediatR;

namespace Domain.Events;

public record UserCreatedEvent(
    Guid UserId,
    DateTime OccurredOn)
    : IDomainEvent, INotification;