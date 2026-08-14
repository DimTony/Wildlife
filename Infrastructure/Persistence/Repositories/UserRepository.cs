using Application.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public sealed class UserRepository
    : Repository<User>, IUserRepository
{
    public UserRepository(AppDbContext db)
        : base(db)
    {
    }

    //public async Task<User?> GetByEmailAsync(
    //    string email,
    //    CancellationToken cancellationToken = default)
    //{
    //    return await Db.Users
    //        .FirstOrDefaultAsync(
    //            x => x.Email == email,
    //            cancellationToken);
    //}

    //public async Task<bool> ExistsByEmailAsync(
    //    string email,
    //    CancellationToken cancellationToken = default)
    //{
    //    return await Db.Users
    //        .AnyAsync(
    //            x => x.Email == email,
    //            cancellationToken);
    //}
}