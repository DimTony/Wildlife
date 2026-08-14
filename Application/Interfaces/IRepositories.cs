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

public interface IUserRepository : IRepository<User>
{
    //Task<User?> GetByIdAsync(
    //    Guid id,
    //    CancellationToken cancellationToken = default);

    //Task<User?> GetByEmailAsync(
    //    string email,
    //    CancellationToken cancellationToken = default);

    //Task<bool> ExistsByEmailAsync(
    //    string email,
    //    CancellationToken cancellationToken = default);

    //void Add(User user);

    //void Remove(User user);
    //void Add(User user);

    //void Remove(User user);
}