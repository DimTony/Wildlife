using Application.Features.Auth.DTOs;
using Application.Interfaces;
using Application.Options;
using Domain.Entities;
using Domain.Enums;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Infrastructure.Services;
public sealed class JwtService(
    IOptions<JwtOptions> options) : IJwtService
{
    private readonly JwtOptions _options = options.Value;

    public string CreateAccessToken(
        User user,
        IEnumerable<string> roles)
    {
        var claims = CreateBaseClaims(user, roles);

        claims.Add(
            new Claim("token_type", "access"));

        return CreateToken(
            claims,
            TimeSpan.FromMinutes(_options.AccessTokenMinutes));
    }

    public (string RawToken, string Hash) CreateRefreshToken()
    {
        var rawToken = Convert.ToBase64String(
            RandomNumberGenerator.GetBytes(64));

        var hash = SHA256.HashData(
            Encoding.UTF8.GetBytes(rawToken));

        return (
            rawToken,
            Convert.ToHexString(hash)
        );
    }
    public string CreateOnboardingToken(
        User user,
        AccountStatus onboardingStep)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new("token_type", "onboarding"),
            new("onboarding_step", onboardingStep.ToString())
        };

        return CreateToken(
            claims,
            TimeSpan.FromMinutes(_options.OnboardingTokenMinutes));
    }

    public string CreateMfaChallengeToken(
        User user)
    {
        var claims = new List<Claim>
        {
            new(
                JwtRegisteredClaimNames.Sub,
                user.Id.ToString()),

            new(
                ClaimTypes.NameIdentifier,
                user.Id.ToString()),

            new(
                "token_type",
                "mfa_challenge")
        };

        return CreateToken(
            claims,
            TimeSpan.FromMinutes(_options.MfaTokenMinutes));
    }

    public MfaChallenge? ValidateMfaChallengeToken(
        string token)
    {
        if (string.IsNullOrWhiteSpace(token))
            return null;

        var handler = new JwtSecurityTokenHandler();

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(
                _options.SigningKey));

        var validationParameters =
            new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,

                IssuerSigningKey = key,

                ValidateIssuer = true,

                ValidIssuer = _options.Issuer,

                ValidateAudience = true,

                ValidAudience = _options.Audience,

                ValidateLifetime = true,

                ClockSkew = TimeSpan.FromSeconds(30),

                RequireExpirationTime = true,

                RequireSignedTokens = true
            };

        try
        {
            var principal = handler.ValidateToken(
                token,
                validationParameters,
                out var validatedToken);

            // Make sure this is actually a JWT.
            if (validatedToken is not JwtSecurityToken jwt)
                return null;

            // Explicitly require our expected signing algorithm.
            if (!string.Equals(
                    jwt.Header.Alg,
                    SecurityAlgorithms.HmacSha256,
                    StringComparison.Ordinal))
            {
                return null;
            }

            // Most important check:
            // an access token or onboarding token must NOT
            // be accepted as an MFA challenge.
            var tokenType =
                principal.FindFirst("token_type")?.Value;

            if (!string.Equals(
                    tokenType,
                    "mfa_challenge",
                    StringComparison.Ordinal))
            {
                return null;
            }

            var userId =
                principal.FindFirst(
                    JwtRegisteredClaimNames.Sub)?.Value
                ??
                principal.FindFirst(
                    ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrWhiteSpace(userId))
                return null;

            return new MfaChallenge(userId);
        }
        catch (SecurityTokenException)
        {
            return null;
        }
        catch (ArgumentException)
        {
            return null;
        }
    }

    private static List<Claim> CreateBaseClaims(
        User user,
        IEnumerable<string> roles)
    {
        var claims = new List<Claim>
    {
        new(
            JwtRegisteredClaimNames.Sub,
            user.Id.ToString()),

        new(
            JwtRegisteredClaimNames.Email,
            user.Email!),

        new(
            ClaimTypes.NameIdentifier,
            user.Id.ToString())
    };

        claims.AddRange(
            roles.Select(role =>
                new Claim(ClaimTypes.Role, role)));

        return claims;
    }

    private string CreateToken(
        IEnumerable<Claim> claims,
        TimeSpan lifetime)
    {
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_options.SigningKey));

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256);

        var now = DateTime.UtcNow;

        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),

            Issuer = _options.Issuer,
            Audience = _options.Audience,

            NotBefore = now,
            IssuedAt = now,
            Expires = now.Add(lifetime),

            SigningCredentials = credentials
        };

        var handler = new JwtSecurityTokenHandler();

        var token = handler.CreateToken(descriptor);

        return handler.WriteToken(token);
    }
}