using Domain.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Events;

public sealed record UserInvitationCreatedEvent(
    Guid InvitationId,
    string InvitationEmail,
    string Token)
    : IDomainEvent, INotification
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}