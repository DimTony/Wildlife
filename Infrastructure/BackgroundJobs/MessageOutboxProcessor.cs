using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text.Json;

namespace Infrastructure.BackgroundJobs;

public sealed class MessageOutboxProcessor
{
    private readonly IOutboxMessageRepository _outbox;
    private readonly IEmailService _emailService;
    private readonly IUnitOfWork _unitOfWork;

    public MessageOutboxProcessor(
        IOutboxMessageRepository outbox,
        IEmailService emailService,
        IUnitOfWork unitOfWork)
    {
        _outbox = outbox;
        _emailService = emailService;
        _unitOfWork = unitOfWork;
    }

    public async Task Process(
    CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;

        var messages = await _outbox.GetDueMessages(
            batchSize: 100,
            nowUtc: now,
            cancellationToken);

        foreach (var message in messages)
        {
            try
            {
                message.MarkProcessing();

                await ProcessMessage(
                    message,
                    cancellationToken);

                message.MarkSent();
            }
            catch (Exception ex)
            {
                if (message.AttemptCount >= 5)
                {
                    message.MarkDeadLetter(
                        ex.Message);
                }
                else
                {
                    message.MarkRetry(
                        ex.Message,
                        CalculateNextAttempt(
                            message.AttemptCount));
                }
            }
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task ProcessMessage(
        OutboxMessage message,
        CancellationToken cancellationToken)
    {
        switch (message.Template)
        {
            case "WelcomeEmail":
            case "AdminPasswordSetupEmail":
            case "UserInvitationEmail":

                await _emailService
                    .SendEmail(
                    message.To,
                    message.Subject,
                    message.Content,
                    cancellationToken);

                break;
        }
    }

    private static DateTime CalculateNextAttempt(
        int attemptCount)
    {
        var delayMinutes =
            Math.Min(
                Math.Pow(2, attemptCount),
                60);

        return DateTime.UtcNow
            .AddMinutes(delayMinutes);
    }

}