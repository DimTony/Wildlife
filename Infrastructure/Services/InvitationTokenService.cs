using Application.Interfaces;
using Microsoft.AspNetCore.WebUtilities;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace Infrastructure.Services;
public class InvitationTokenService : IInvitationTokenService
{
    public (string RawToken, string Hash) Create()
    {
        var bytes = RandomNumberGenerator.GetBytes(32);

        var rawToken =
            WebEncoders.Base64UrlEncode(bytes);

        var hashBytes =
            SHA256.HashData(bytes);

        var hash =
            Convert.ToHexString(hashBytes);

        return (rawToken, hash);
    }

    public string Hash(string token)
    {
        var bytes =
            WebEncoders.Base64UrlDecode(token);

        var hash =
            SHA256.HashData(bytes);

        return Convert.ToHexString(hash);
    }
}