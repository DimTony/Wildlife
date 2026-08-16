using Application.Features.Onboarding.Commands;
using Domain.Constants;
using Domain.Entities;
using Domain.Events;
using Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Security.Cryptography;
using System.Text;

namespace Infrastructure.Persistence.Seeder;

public sealed class AdminSeeder
{
    private readonly UserManager<User> _userManager;
    private readonly IConfiguration _configuration; 
    private readonly ILogger<AdminSeeder> _logger;

    public AdminSeeder(
        UserManager<User> userManager,
        IConfiguration configuration,
        ILogger<AdminSeeder> logger)
    {
        _userManager = userManager;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task Seed()
    {
        var existingAdmins =
            await _userManager.GetUsersInRoleAsync(
                Roles.SuperAdmin);

        if (existingAdmins.Any())
            return;

        var user = User.Create(
            _configuration["BootstrapAdmin:Email"]!,
            _configuration["BootstrapAdmin:FirstName"]!,
            _configuration["BootstrapAdmin:LastName"]!,
            emailConfirmed: true);

        user.SetPasswordChangeRequired();

        var temporaryPassword = PasswordGenerator.Generate();

        var result = await _userManager.CreateAsync(
            user,
            temporaryPassword);

        if (!result.Succeeded)
        {
            throw new Exception(
                string.Join("; ", result.Errors.Select(x => x.Description)));
        }

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);

        //_logger.LogInformation(
        //    "Generated reset token for {UserId}. Length={Length}, Hash={Hash}",
        //    user.Id,
        //    token.Length,
        //    Convert.ToHexString(
        //        SHA256.HashData(
        //            Encoding.UTF8.GetBytes(token))));

        user.RaiseDomainEvent(new AdminCreatedEvent(user.Id, user.Email!, user.FirstName, token));

        await _userManager.AddToRoleAsync(
            user,
            Roles.SuperAdmin);

        await _userManager.UpdateAsync(user);
    }
}
