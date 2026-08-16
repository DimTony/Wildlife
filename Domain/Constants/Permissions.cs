using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Constants;

public static class Permissions
{
    public const string UsersInvite =
        "users.invite";

    public const string UsersInviteExpeditionManager =
        "users.invite.expedition.manager";

    public const string UsersInviteOperationsOfficer =
        "users.invite.operations.officer";

    public const string UsersSuspend =
        "users.suspend";

    public const string UsersDelete =
        "users.delete";

    public const string CreateExpedition =
        "create.expedition";
}