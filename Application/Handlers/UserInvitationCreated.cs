using Application.Interfaces;
using Domain.Entities;
using Domain.Events;
using MediatR;
using Microsoft.Extensions.Configuration;

namespace Application.Handlers;

public sealed class UserInvitationCreatedHandler(
    IOutboxMessageRepository outbox,
    IEmailTemplateFactory emailTemplateFactory,
    IConfiguration configuration)
    : INotificationHandler<UserInvitationCreatedEvent>
{
    public async Task Handle(
        UserInvitationCreatedEvent notification,
        CancellationToken cancellationToken)
    {
        var frontendUrl =
            configuration["Application:FrontendUrl"]
            ?? throw new InvalidOperationException(
                "Application:FrontendUrl is not configured.");

        var inviteEndpoint =
            configuration["Application:FrontendInviteEndpoint"]
            ?? throw new InvalidOperationException(
                "Application:FrontendInviteEndpoint is not configured.");

        var inviteUrl =
            $"{frontendUrl.TrimEnd('/')}/{inviteEndpoint.Trim('/')}" +
            $"?token={notification.Token}";

        var content = emailTemplateFactory.RenderUserInvitationEmail(
            inviteUrl);

        var outboxMessage = OutboxMessage.Create(
            to: notification.InvitationEmail,
            subject: "You have been invited to join Wildlife",
            template: "UserInvitationEmail",
            content: content);

        outbox.Add(outboxMessage);
    }
}
