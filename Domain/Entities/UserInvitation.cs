using Domain.Common;
using Domain.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities;

public class UserInvitation : EntityBase
{
    private readonly List<UserInvitationRole> _roles = [];

    public string Email { get; private set; } = null!;

    public string TokenHash { get; private set; } = null!;

    public Guid InvitedByUserId { get; private set; }

    public DateTime ExpiresAt { get; private set; }

    public DateTime? AcceptedAt { get; private set; }

    public bool IsRevoked { get; private set; }

    public IReadOnlyCollection<UserInvitationRole> Roles =>
        _roles.AsReadOnly();

    private UserInvitation()
    {
    }

    public static UserInvitation Create(
        string email,
        string tokenHash,
        string rawToken,
        Guid invitedByUserId,
        DateTime expiresAt)
    {
        var invitation = new UserInvitation
        {
            Email = email,
            TokenHash = tokenHash,
            InvitedByUserId = invitedByUserId,
            ExpiresAt = expiresAt,
        };

        invitation.RaiseDomainEvent(
            new UserInvitationCreatedEvent(
                invitation.Id,
                invitation.Email,
                rawToken));

        return invitation;
    }

    public void AddRole(string role)
    {
        if (_roles.Any(x => x.Role == role))
            return;

        _roles.Add(
            UserInvitationRole.Create(
                Id,
                role));

        Touch();
    }

    public void Accept()
    {
        if (AcceptedAt is not null)
            throw new InvalidOperationException(
                "Invitation has already been accepted.");

        AcceptedAt = DateTime.UtcNow;
        Touch();
    }

    public void Revoke()
    {
        IsRevoked = true;
        Touch();
    }

    public bool IsValid(DateTime now)
    {
        return !IsRevoked
            && AcceptedAt is null
            && ExpiresAt > now;
    }
}