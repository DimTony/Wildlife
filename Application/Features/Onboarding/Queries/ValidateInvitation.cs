using Application.Features.Onboarding.DTOs;
using Application.Interfaces;
using Domain.Common;
using FluentValidation;
using MediatR;

namespace Application.Features.Onboarding.Queries;

public record ValidateInvitationQuery(string Token)
    : IRequest<Result<InvitationInfoResponse>>;

public class ValidateInvitationQueryValidator
    : AbstractValidator<ValidateInvitationQuery>
{
    public ValidateInvitationQueryValidator()
    {
        RuleFor(x => x.Token)
            .NotEmpty()
            .WithMessage("Invitation token is required.");
    }
}

public class ValidateInvitationHandler(
    IInvitationRepository invitations,
    IInvitationTokenService tokenService)
    : IRequestHandler<
        ValidateInvitationQuery,
        Result<InvitationInfoResponse>>
{
    public async Task<Result<InvitationInfoResponse>> Handle(
        ValidateInvitationQuery query,
        CancellationToken ct)
    {
        var tokenHash = tokenService.Hash(query.Token);

        var invitation = await invitations.GetByTokenHash(
            tokenHash,
            ct);

        if (invitation is null)
        {
            return Result<InvitationInfoResponse>.Failure(
                Error.NotFound("Invitation not found."));
        }

        if (invitation.IsRevoked)
        {
            return Result<InvitationInfoResponse>.Failure(
                Error.Validation("Invitation has been revoked."));
        }

        if (invitation.AcceptedAt is not null)
        {
            return Result<InvitationInfoResponse>.Failure(
                Error.Conflict("Invitation has already been accepted."));
        }

        if (invitation.ExpiresAt <= DateTime.UtcNow)
        {
            return Result<InvitationInfoResponse>.Failure(
                Error.Validation("Invitation has expired."));
        }

        return Result<InvitationInfoResponse>.Success(
            new InvitationInfoResponse(
                invitation.Email,
                invitation.Roles
                    .Select(x => x.Role)
                    .ToList(),
                invitation.ExpiresAt));
    }
}