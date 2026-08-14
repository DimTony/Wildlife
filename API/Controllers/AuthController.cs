using API.Extensions;
using Application.Features.Auth.Commands;
using Application.Features.Auth.DTOs;
using Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace API.Controllers;

[EnableRateLimiting("Api")]
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator) => _mediator = mediator;


    [HttpPost("Register")]
    [EnableRateLimiting("Auth")]
    public async Task<ActionResult<Result<MessageResponse>>> Register(RegisterRequest request)
    {
        var (ip, ua) = GetRequestContext();
        var result = await _mediator.Send(
            new RegisterCommand(request.Email, request.Password, request.FirstName, request.LastName, ip, ua));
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