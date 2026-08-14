using MediatR;
using Domain.Events;

namespace Application.Handlers;

public sealed class UserCreatedHandler
    : INotificationHandler<UserCreatedEvent>
{
    public async Task Handle(
        UserCreatedEvent notification,
        CancellationToken cancellationToken)
    {
        //await _emailService.SendWelcomeEmail(
        //    notification.UserId);

        //await _notificationService.CreateNotification(
        //    notification.UserId);
    }
}