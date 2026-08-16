using Domain.Common;
using MediatR;

namespace Domain.Events;
public sealed record AdminCreatedEvent(
    Guid UserId,
    string Email,
    string FirstName,
    string PasswordResetToken)
    : IDomainEvent, INotification
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}