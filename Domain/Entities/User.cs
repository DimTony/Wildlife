using Domain.Common;
using Domain.Enums;
using Domain.Events;
using Microsoft.AspNetCore.Identity;
using System.Net.NetworkInformation;

namespace Domain.Entities;

public sealed class User : IdentityUser<Guid>, IHasDomainEvents
{
    public string FirstName { get; private set; } = null!;
    public string LastName { get; private set; } = null!;
    public string? ProfilePictureUrl { get; private set; }
    public AccountStatus Status { get; set; }

    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    private readonly List<IDomainEvent> _domainEvents = new();

    public IReadOnlyCollection<IDomainEvent> DomainEvents
        => _domainEvents.AsReadOnly();

    private User()
    {
        // Required by EF Core
    }

    public static User Create(
        string email,
        string firstName,
        string lastName,
        bool emailConfirmed = false,
        string? profilePictureUrl = null)
    {
        var now = DateTime.UtcNow;

        return new User
        {
            Id = Guid.NewGuid(),
            Email = email,
            UserName = email,
            FirstName = firstName,
            LastName = lastName,
            ProfilePictureUrl = profilePictureUrl,
            Status = AccountStatus.PendingEmailVerification,
            CreatedAt = now,
            UpdatedAt = now,
            EmailConfirmed = emailConfirmed,
        };
    }

    public void SetPasswordChangeRequired()
    {
        Status = AccountStatus.PendingPasswordChange;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetEmailVerificationRequired()
    {
        Status = AccountStatus.PendingEmailVerification;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetApprovalRequired()
    {
        Status = AccountStatus.PendingApproval;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetMfaSetupRequired()
    {
        Status = AccountStatus.PendingMfaSetup;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetActive()
    {
        Status = AccountStatus.Active;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetSuspended()
    {
        Status = AccountStatus.Suspended;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetLocked()
    {
        Status = AccountStatus.Locked;
        UpdatedAt = DateTime.UtcNow;
    }

    public void RaiseDomainEvent(IDomainEvent domainEvent)
    {
        _domainEvents.Add(domainEvent);
    }

    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }
}