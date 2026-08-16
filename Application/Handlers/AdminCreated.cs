using Application.Interfaces;
using Domain.Entities;
using Domain.Events;
using MediatR;
using Microsoft.Extensions.Configuration;

namespace Application.Handlers;
public sealed class AdminCreatedEventHandler(
    IOutboxMessageRepository outbox,
    IEmailTemplateFactory emailTemplateFactory,
    IConfiguration configuration)
    : INotificationHandler<AdminCreatedEvent>
{
    public async Task Handle(
        AdminCreatedEvent notification,
        CancellationToken cancellationToken)
    {
        var frontendUrl =
            configuration["Application:FrontendUrl"]
            ?? throw new InvalidOperationException(
                "Application:FrontendUrl is not configured.");

        var frontendResetPasswordEndpoint =
            configuration["Application:OnboardingResetPasswordFrontendUrl"]
            ?? throw new InvalidOperationException(
                "Application:OnboardingResetPasswordFrontendUrl is not configured.");

        var setupUrl =
            $"{frontendUrl.TrimEnd('/')}/{frontendResetPasswordEndpoint}" +
            $"?userId={notification.UserId}" +
            $"&token={Uri.EscapeDataString(notification.PasswordResetToken)}";

        var content = emailTemplateFactory.RenderAdminPasswordSetupEmail(
            notification.FirstName,
            setupUrl);

        var outboxMessage = OutboxMessage.Create(
            to: notification.Email,
            subject: "Set up your administrator account",
            template: "AdminPasswordSetupEmail",
            content: content);

        outbox.Add(outboxMessage);
    }
}