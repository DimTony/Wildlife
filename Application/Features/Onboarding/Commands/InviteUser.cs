using Application.Features.Auth.DTOs;
using Application.Features.Onboarding.DTOs;
using Application.Interfaces;
using Domain.Common;
using Domain.Constants;
using Domain.Entities;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Onboarding.Commands;
public record InviteUserCommand(
    string Email,
    IReadOnlyCollection<string> Roles,
    string? IpAddress = null)
    : ICommand<Result<MessageResponse>>, IAuditableCommand
{
    public string? EntityName => nameof(User);
    public string? EntityId => null;
}

public class InviteUserCommandValidator
    : AbstractValidator<InviteUserCommand>
{
    public InviteUserCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress();

        RuleFor(x => x.Roles)
            .NotEmpty()
            .Must(x => x.Count > 0)
            .WithMessage("At least one role is required.");

        RuleForEach(x => x.Roles)
            .NotEmpty();
    }
}

public class InviteUserHandler(
    UserManager<User> userManager,
    RoleManager<IdentityRole<Guid>> roleManager,
    ICurrentUser currentUser,
    IInvitationRepository invitations,
    IPermissionService permissionService,
    IInvitationTokenService tokenService)
    : IRequestHandler<
        InviteUserCommand,
        Result<MessageResponse>>
{
    public async Task<Result<MessageResponse>> Handle(
        InviteUserCommand cmd,
        CancellationToken ct)
    {
        var userId = currentUser.UserId;

        var inviter = await userManager.FindByIdAsync(
            userId.ToString()!);

        if (inviter is null)
        {
            return Result<MessageResponse>.Failure(
                Error.Unauthorized("Unable to invite user."));
        }

        var email = cmd.Email.Trim().ToLowerInvariant();

        var existingUser =
            await userManager.FindByEmailAsync(email);

        if (existingUser is not null)
        {
            return Result<MessageResponse>.Failure(
                Error.Conflict(
                    "A user with this email already exists."));
        }

        // Validate requested roles here.
        foreach (var role in cmd.Roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                return Result<MessageResponse>.Failure(
                    Error.Validation(
                        $"Role '{role}' does not exist."));
            }
        }

        foreach (var role in cmd.Roles)
        {
            var permission = role switch
            {
                Roles.ExpeditionManager =>
                    Permissions.UsersInviteExpeditionManager,

                Roles.OperationsOfficer =>
                    Permissions.UsersInviteOperationsOfficer,

                _ =>
                    Permissions.UsersInvite
            };

            var hasPermission =
                await permissionService.HasPermission(permission, ct);

            if (!hasPermission)
            {
                return Result<MessageResponse>.Failure(
                    Error.Forbidden(
                        $"You are not allowed to invite users with the '{role}' role."));
            }
        }

        // Check whether current administrator
        // is allowed to assign these roles.

        var (rawToken, hash) =
            tokenService.Create();

        var invitation = UserInvitation.Create(
            email,
            hash,
            rawToken,
            inviter.Id,
            DateTime.UtcNow.AddDays(3));

        // Add roles to invitation
        foreach (var role in cmd.Roles)
        {
            invitation.AddRole(role);
        }

        invitations.Add(invitation);

        return Result<MessageResponse>.Success(
            new MessageResponse("User invited successfully."));
    }
}