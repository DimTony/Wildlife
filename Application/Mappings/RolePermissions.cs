using Domain.Constants;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Mappings;

public static class RolePermissions
{
    public static readonly IReadOnlyDictionary<
        string,
        IReadOnlyCollection<string>> Map =
        new Dictionary<
            string,
            IReadOnlyCollection<string>>
        {
            [Roles.SuperAdmin] =
            [
                Permissions.UsersInvite,
                Permissions.UsersInviteExpeditionManager,
                Permissions.UsersInviteOperationsOfficer,
                Permissions.CreateExpedition
            ],

            [Roles.ExpeditionManager] =
            [
                Permissions.UsersInvite,
                Permissions.UsersInviteOperationsOfficer
            ],

            [Roles.OperationsOfficer] =
            [
                Permissions.UsersInvite
            ]
        };
}