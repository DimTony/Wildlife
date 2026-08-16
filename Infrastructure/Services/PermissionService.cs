using Application.Interfaces;
using Infrastructure.Authorization;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Services;

public sealed class PermissionService(
    IAuthorizationService authorizationService,
    ICurrentUser currentUser)
    : IPermissionService
{
    public async Task<bool> HasPermission(
        string permission,
        CancellationToken cancellationToken = default)
    {
        var result = await authorizationService.AuthorizeAsync(
            currentUser.Principal,
            null,
            new PermissionRequirement(permission));

        return result.Succeeded;
    }
}