using Application.Interfaces;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Infrastructure.Services;

public sealed class UserContext : IUserContext
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UserContext(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private HttpContext? HttpContext =>
        _httpContextAccessor.HttpContext;

    public Guid? UserId
    {
        get
        {
            var value = HttpContext?
                .User
                .FindFirstValue(ClaimTypes.NameIdentifier);

            return Guid.TryParse(value, out var userId)
                ? userId
                : null;
        }
    }

    public string Email =>
        HttpContext?
            .User
            .FindFirstValue(ClaimTypes.Email)
        ?? string.Empty;

    public string IpAddress =>
        HttpContext?
            .Connection
            .RemoteIpAddress?
            .ToString()
        ?? string.Empty;
}