using Application.Interfaces;
using Domain.Entities;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Infrastructure.Services;

public sealed class CurrentUser(
    IHttpContextAccessor httpContextAccessor)
    : ICurrentUser
{
    public ClaimsPrincipal Principal =>
        httpContextAccessor.HttpContext?.User
        ?? new ClaimsPrincipal();

    public Guid? UserId
    {
        get
        {
            var value =
                Principal?.FindFirstValue(
                    ClaimTypes.NameIdentifier);

            return Guid.TryParse(value, out var id)
                ? id
                : null;
        }
    }

    public string? Email =>
        Principal?.FindFirstValue(ClaimTypes.Email);

    public bool IsAuthenticated =>
        Principal?.Identity?.IsAuthenticated ?? false;

    public string? TokenType =>
        Principal?.FindFirstValue("token_type");

    public string? OnboardingStep =>
        Principal?.FindFirstValue("onboarding_step");

    public bool IsInRole(string role) =>
        Principal?.IsInRole(role) ?? false;

    public string IpAddress =>
        HttpContext?
            .Connection
            .RemoteIpAddress?
            .ToString()
        ?? string.Empty;

    private HttpContext? HttpContext =>
        httpContextAccessor.HttpContext;
}