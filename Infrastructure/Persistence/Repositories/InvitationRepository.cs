using Application.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public sealed class InvitationRepository
    : Repository<UserInvitation>, IInvitationRepository
{
    public InvitationRepository(AppDbContext db)
        : base(db)
    {
    }
    public async Task<UserInvitation?> GetByTokenHash(
        string tokenHash,
        CancellationToken ct = default)
    {
        return await Db.UserInvitations
            .Include(x => x.Roles)
            .SingleOrDefaultAsync(
                x => x.TokenHash == tokenHash,
                ct);
    }


}