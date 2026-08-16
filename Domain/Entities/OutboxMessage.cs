using Domain.Common;
using Domain.Enums;

namespace Domain.Entities;
public sealed class OutboxMessage : EntityBase
{
    private OutboxMessage() { }

    public string To { get; private set; } = null!;
    public string Subject { get; private set; } = null!;
    public string Template { get; private set; } = null!;
    public string Content { get; private set; } = null!;

    public EmailOutboxStatus Status { get; private set; }

    public int AttemptCount { get; private set; }
    public DateTime? SentAt { get; private set; }
    public DateTime? LastAttemptAt { get; private set; }
    public DateTime? NextAttemptAt { get; private set; }

    public string? Error { get; private set; }

    public static OutboxMessage Create(
        string to,
        string subject,
        string template,
        string content)
    {
        return new OutboxMessage
        {
            To = to,
            Subject = subject,
            Template = template,
            Content = content,
            Status = EmailOutboxStatus.Pending,
            NextAttemptAt = DateTime.UtcNow
        };
    }

    public void MarkProcessing()
    {
        Status = EmailOutboxStatus.Processing;
        AttemptCount++;
        LastAttemptAt = DateTime.UtcNow;

        Touch();
    }

    public void MarkRetry(
        string error,
        DateTime nextAttemptAt)
    {
        Status = EmailOutboxStatus.Pending;

        Error = error;
        NextAttemptAt = nextAttemptAt;

        Touch();
    }

    public void MarkSent()
    {
        Status = EmailOutboxStatus.Sent;
        SentAt = DateTime.UtcNow;
        Error = null;
        NextAttemptAt = null;

        Touch();
    }

    public void MarkFailed(string error, DateTime nextAttemptAtUtc)
    {
        Status = EmailOutboxStatus.Failed;
        Error = error;
        NextAttemptAt = nextAttemptAtUtc;

        Touch();
    }

    public void MarkDeadLetter(string error)
    {
        Status = EmailOutboxStatus.Failed;

        Error = error;

        Touch();
    }

    public void MarkPending()
    {
        Status = EmailOutboxStatus.Pending;

        Touch();
    }
}