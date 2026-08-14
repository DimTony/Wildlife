using Application.Interfaces;
using Domain.Common;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using System.Text.Json;

namespace Infrastructure.Services;
public interface IRateLimitAuditService
{
    Task LogRejectedRequestAsync(
        HttpContext httpContext,
        CancellationToken cancellationToken);
}

public sealed class RateLimitAuditService
    : IRateLimitAuditService
{
    private readonly AppDbContext _context;

    public RateLimitAuditService(
        AppDbContext context)
    {
        _context = context;
    }

    public async Task LogRejectedRequestAsync(
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        Guid? userId = null;

        var userIdValue =
            httpContext.User.FindFirstValue(
                ClaimTypes.NameIdentifier);

        if (Guid.TryParse(userIdValue, out var parsed))
        {
            userId = parsed;
        }

        var audit = new AuditLog
        {
            //Id = Guid.NewGuid(),
            UserId = userId,
            Action = "RateLimitExceeded",
            EntityName = null,
            EntityId = null,
            OccurredOnUtc = DateTime.UtcNow,
            //Payload = $"{httpContext.Request.Method} {httpContext.Request.Path}",
            Payload = JsonSerializer.Serialize(new
            {
                Method = httpContext.Request.Method,
                Path = httpContext.Request.Path,
                QueryString = httpContext.Request.QueryString.ToString(),
                UserAgent = httpContext.Request.Headers.UserAgent.ToString()
            }),
            IpAddress =
                httpContext.Connection.RemoteIpAddress?.ToString(),
            Outcome = AuditOutcome.SecurityBlocked,
            ErrorMessage = "Rate limit exceeded"
        };

        _context.AuditLogs.Add(audit);

        await _context.SaveChangesAsync(
            cancellationToken);
    }
}