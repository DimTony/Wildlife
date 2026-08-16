using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Repositories;

public sealed class OutboxMessageRepository
    : Repository<OutboxMessage>, IOutboxMessageRepository
{
    public OutboxMessageRepository(AppDbContext db)
        : base(db)
    {
    }

    public async Task<IReadOnlyList<OutboxMessage>> GetDueMessages(
        int batchSize,
        DateTime nowUtc,
        CancellationToken cancellationToken = default)
    {
        return await Db.OutboxMessages
            .Where(x =>
                (x.Status == EmailOutboxStatus.Pending &&
                 x.NextAttemptAt <= nowUtc)
             ||
                (x.Status == EmailOutboxStatus.Processing &&
                 x.LastAttemptAt < nowUtc.AddMinutes(-10)))
            .OrderBy(x => x.NextAttemptAt)
            .Take(batchSize)
            .ToListAsync(cancellationToken);
    }
}
