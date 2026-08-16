using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class UserInvitationRoleConfiguration
    : IEntityTypeConfiguration<UserInvitationRole>
{
    public void Configure(EntityTypeBuilder<UserInvitationRole> builder)
    {
        builder.ToTable("UserInvitationRoles");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.InvitationId)
            .IsRequired();

        builder.Property(x => x.Role)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(x => new
        {
            x.InvitationId,
            x.Role
        })
        .IsUnique();

        builder.HasOne(x => x.Invitation)
            .WithMany(x => x.Roles)
            .HasForeignKey(x => x.InvitationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}