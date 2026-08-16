using Domain.Entities;

namespace Application.Interfaces;

public interface IRepository<TEntity>
    where TEntity : class
{
    void Add(TEntity entity);

    void Remove(TEntity entity);

    Task<TEntity?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}

public interface IInvitationRepository : IRepository<UserInvitation>
{
    Task<UserInvitation?> GetByTokenHash(
        string tokenHash,
        CancellationToken cancellationToken = default);
}
public interface IOutboxMessageRepository : IRepository<OutboxMessage>
{
    Task<IReadOnlyList<OutboxMessage>> GetDueMessages(
        int batchSize,
        DateTime nowUtc,
        CancellationToken cancellationToken = default);
}

public interface IRefreshTokenRepository : IRepository<RefreshToken>
{
}

public interface IUserRepository : IRepository<User>
{
}
