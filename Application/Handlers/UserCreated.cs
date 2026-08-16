using Application.Interfaces;
using Domain.Entities;
using Domain.Events;
using MediatR;
using System.Text.Json;

namespace Application.Handlers;

public sealed class UserCreatedEventHandler(
    IOutboxMessageRepository outbox,
    IEmailTemplateFactory emailTemplateFactory)
    : INotificationHandler<UserCreatedEvent>
{
    public async Task Handle(
        UserCreatedEvent notification,
        CancellationToken cancellationToken)
    {
        var content = emailTemplateFactory.RenderWelcomeEmail(
            notification.FirstName,
            notification.Email);

        var outboxMessage = OutboxMessage.Create(
            to: notification.Email,
            subject: "Welcome to Our Service!",
            template: "WelcomeEmail",
            content: content);

        outbox.Add(outboxMessage);

        await Task.CompletedTask;
    }
}