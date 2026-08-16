using API.Extensions;
using Application.Features.Auth.DTOs;
using Application.Features.Onboarding.Commands;
using Application.Features.Onboarding.DTOs;
using Application.Features.Onboarding.Queries;
using Azure.Core;
using Domain.Common;
using Domain.Constants;
using Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using System.Reflection;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OnboardingController : ControllerBase
{
    private readonly IMediator _mediator;

    public OnboardingController(IMediator mediator) => _mediator = mediator;

    [HttpPost("Invite")]
    [Authorize(Policy = Permissions.UsersInvite)]
    public async Task<ActionResult<Result<MessageResponse>>> Invite(
        InviteUserRequest request)
    {
        var result = await _mediator.Send(
            new InviteUserCommand(
                request.Email,
                request.Roles));

        return result.ToHttpResponse(this);
    }

    [HttpPost("ResetPassword")]
    public async Task<ActionResult<Result<OnboardingTokenResponse>>> ResetPassword(
        [FromQuery] Guid userId,
        [FromQuery] string token,
        OnboardingResetPasswordRequest request)
    {
        var result = await _mediator.Send(
            new ResetPasswordCommand(
                userId,
                token,
                request.NewPassword));

        return result.ToHttpResponse(this);
    }

    //[Authorize(Policy = "PendingPasswordChange")]
    //[HttpPost("ChangeInitialPassword")]
    //public async Task<ActionResult<Result<MessageResponse>>> ChangeInitialPassword(ChangeInitialPasswordRequest request)
    //{
    //    var result = await _mediator.Send(
    //        new ChangeInitialPasswordCommand(request.CurrentPassword, request.NewPassword));
    //    return result.ToHttpResponse(this);
    //}

    [Authorize(Policy = "PendingMfaSetup")]
    [HttpPost("SetupMfa")]
    public async Task<ActionResult<Result<MfaSetupResponse>>> SetupMfa()
    {
        var result = await _mediator.Send(
            new SetupMfaCommand());
        return result.ToHttpResponse(this);
    }

    [Authorize(Policy = "PendingMfaSetup")]
    [HttpPost("ConfirmMfa")]
    public async Task<ActionResult<Result<MfaConfirmationResponse>>> ConfirmMfa(ConfirmMfaRequest request)
    {
        var result = await _mediator.Send(
            new ConfirmMfaCommand(request.Code));
        return result.ToHttpResponse(this);
    }

    /// <summary>
    /// Validates an invitation token and returns invitation details.
    /// </summary>
    [HttpPost("Invitation/Validate")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Result<InvitationInfoResponse>>> ValidateInvitation(
        [FromBody] ValidateInvitationRequest request,
        CancellationToken cancellationToken)
    {

        var result = await _mediator.Send(
            new ValidateInvitationQuery(request.Token),
            cancellationToken);

        return result.ToHttpResponse(this);
    }

    /// <summary>
    /// Accepts an invitation and creates the user account.
    /// </summary>
    [HttpPost("Invitation/Accept")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<Result<OnboardingTokenResponse>>> AcceptInvitation(
        [FromBody] AcceptInvitationRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new AcceptInvitationCommand(
                request.Token,
                request.Password,
                request.FirstName,
                request.LastName),
            cancellationToken);

        return result.ToHttpResponse(this);

    }

}