using Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities;

public class UserInvitationRole : EntityBase
{
    public Guid InvitationId { get; private set; }

    public string Role { get; private set; } = null!;

    public UserInvitation Invitation { get; private set; } = null!;

    private UserInvitationRole()
    {
    }

    private UserInvitationRole(
        Guid invitationId,
        string role)
    {
        InvitationId = invitationId;
        Role = role;
    }

    public static UserInvitationRole Create(
        Guid invitationId,
        string role)
    {
        return new UserInvitationRole(
            invitationId,
            role);
    }
}