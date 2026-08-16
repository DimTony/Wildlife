using API.Extensions;
using Application.Features.Auth.Commands;
using Application.Features.Auth.DTOs;
using Application.Features.Onboarding.DTOs;
using Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace API.Controllers;

[EnableRateLimiting("Auth")]
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator) => _mediator = mediator;


    //[HttpPost("Register")]
    //[EnableRateLimiting("Auth")]
    //public async Task<ActionResult<Result<MessageResponse>>> Register(RegisterRequest request)
    //{
    //    var (ip, ua) = GetRequestContext();
    //    var result = await _mediator.Send(
    //        new RegisterCommand(request.Email, request.Password, request.FirstName, request.LastName, ip, ua));
    //    return result.ToHttpResponse(this);
    //}

    [HttpPost("Login")]
    public async Task<ActionResult<Result<AuthResponse>>> Login(AuthLoginRequest request)
    {
        var (ip, ua) = GetRequestContext();
        var result = await _mediator.Send(
            new LoginCommand(request.Email, request.Password, ip, ua));
        return result.ToHttpResponse(this);
    }

    [HttpPost("Mfa/Verify")]
    public async Task<ActionResult<Result<AuthResponse>>> VerifyMfa(VerifyMfaRequest request)
    {
        var (ip, ua) = GetRequestContext();
        var result = await _mediator.Send(
            new VerifyMfaCommand(request.MfaToken, request.Code, ip, ua));
        return result.ToHttpResponse(this);
    }

    [Authorize(Policy = "AccessToken")]
    [HttpPost("Mfa/Disable")]
    public async Task<ActionResult<Result<MessageResponse>>> DisableMfa(DisableMfaRequest request)
    {
        var result = await _mediator.Send(
            new DisableMfaCommand(request.Code));
        return result.ToHttpResponse(this);
    }

    [Authorize(Policy = "AccessToken")]
    [HttpPost("Mfa/Setup")]
    public async Task<ActionResult<Result<MfaSetupResponse>>> SetupMfa()
    {
        var result = await _mediator.Send(
            new SetupMfaCommand());
        return result.ToHttpResponse(this);
    }

    [Authorize(Policy = "AccessToken")]
    [HttpPost("Mfa/Enable")]
    public async Task<ActionResult<Result<MfaConfirmationResponse>>> EnableMfa(DisableMfaRequest request)
    {
        var result = await _mediator.Send(
            new EnableMfaCommand(request.Code));
        return result.ToHttpResponse(this);
    }

    private (string? ip, string? ua) GetRequestContext()
    {
        var ip = GetClientIpAddress();
        var ua = Request.Headers.UserAgent.ToString();
        return (ip, ua);
    }

    private string? GetClientIpAddress()
    {
        // Parse X-Forwarded-For: take left-most comma-separated value
        var xForwardedFor = Request.Headers["X-Forwarded-For"].FirstOrDefault();
        if (!string.IsNullOrWhiteSpace(xForwardedFor))
        {
            var ips = xForwardedFor.Split(',');
            var clientIp = ips[0].Trim();

            // Validate that it's a valid IP address
            if (System.Net.IPAddress.TryParse(clientIp, out _))
            {
                return clientIp;
            }
        }

        // Fall back to RemoteIpAddress
        return HttpContext.Connection.RemoteIpAddress?.ToString();
    }

}