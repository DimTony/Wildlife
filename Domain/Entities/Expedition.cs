using Domain.Common;
using Domain.Enums;

namespace Domain.Entities;

public class Expedition : EntityBase
{
    public string Name { get; private set; } = null!;
    public string Code { get; private set; } = null!;

    public string Description { get; private set; } = null!;

    public string Country { get; private set; } = null!;
    public string Location { get; private set; } = null!;

    public DateOnly StartDate { get; private set; }
    public DateOnly EndDate { get; private set; }

    public int Capacity { get; private set; }

    //public int ConfirmedParticipants =>
    //Registrations.Count(x => x.Status == RegistrationStatus.Confirmed);

    //public int AvailableSpots =>
    //    Math.Max(0, Capacity - ConfirmedParticipants);

    public ExpeditionStatus Status { get; private set; }

    public bool IsPublished { get; private set; }

    public DateTime? PublishedAt { get; private set; }

    //public bool IsRegistrationOpen()
    //{
    //    return Status == ExpeditionStatus.Published
    //        && IsPublished
    //        && DateOnly.FromDateTime(DateTime.UtcNow) < StartDate
    //        && AvailableSpots > 0;
    //}

    //public ICollection<OnboardingStepDefinition> StepDefinitions { get; private set; } = [];
    //public ICollection<HealthQuestion> HealthQuestions { get; private set; } = [];
    //public ICollection<EquipmentItem> EquipmentItems { get; private set; } = [];
    //public ICollection<Registration> Registrations { get; private set; } = [];
    //public ICollection<FleetRegistration> FleetRegistrations { get; private set; } = [];

    private Expedition()
    {
    }

    public static Expedition Create(
        string name,
        string code,
        string description,
        string country,
        string location,
        DateOnly startDate,
        DateOnly endDate,
        int capacity)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException(
                "Expedition name is required.",
                nameof(name));

        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException(
                "Expedition code is required.",
                nameof(code));

        if (string.IsNullOrWhiteSpace(country))
            throw new ArgumentException(
                "Country is required.",
                nameof(country));

        if (string.IsNullOrWhiteSpace(location))
            throw new ArgumentException(
                "Location is required.",
                nameof(location));

        if (endDate < startDate)
            throw new ArgumentException(
                "End date cannot be before start date.");

        if (capacity <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(capacity),
                "Capacity must be greater than zero.");

        return new Expedition
        {
            Name = name.Trim(),
            Code = code.Trim().ToUpperInvariant(),
            Description = description?.Trim() ?? string.Empty,
            Country = country.Trim(),
            Location = location.Trim(),
            StartDate = startDate,
            EndDate = endDate,
            Capacity = capacity,
            Status = ExpeditionStatus.Draft
        };
    }

    public void UpdateDetails(
    string name,
    string code,
    string description,
    string country,
    string location,
    DateOnly startDate,
    DateOnly endDate)
    {
        if (IsPublished)
            throw new InvalidOperationException(
                "Published expeditions cannot have their details changed.");

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException(
                "Expedition name is required.",
                nameof(name));

        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException(
                "Expedition code is required.",
                nameof(code));

        if (endDate < startDate)
            throw new ArgumentException(
                "End date cannot be before start date.");

        Name = name.Trim();
        Code = code.Trim().ToUpperInvariant();
        Description = description?.Trim() ?? string.Empty;
        Country = country.Trim();
        Location = location.Trim();
        StartDate = startDate;
        EndDate = endDate;

        Touch();
    }

    //public void ChangeCapacity(int capacity)
    //{
    //    if (capacity <= 0)
    //        throw new ArgumentOutOfRangeException(
    //            nameof(capacity),
    //            "Capacity must be greater than zero.");

    //    if (capacity < ConfirmedParticipants)
    //        throw new InvalidOperationException(
    //            "Capacity cannot be lower than the number of confirmed participants.");

    //    Capacity = capacity;

    //    Touch();
    //}

    public void Publish()
    {
        if (Status != ExpeditionStatus.Draft)
            throw new InvalidOperationException(
                "Only draft expeditions can be published.");

        if (StartDate < DateOnly.FromDateTime(DateTime.UtcNow))
            throw new InvalidOperationException(
                "An expedition cannot be published after its start date.");

        Status = ExpeditionStatus.Published;
        IsPublished = true;
        PublishedAt = DateTime.UtcNow;

        Touch();
    }

    public void Start()
    {
        if (Status != ExpeditionStatus.Published)
            throw new InvalidOperationException(
                "Only published expeditions can be started.");

        Status = ExpeditionStatus.InProgress;

        Touch();
    }

    public void Close()
    {
        if (Status != ExpeditionStatus.Published)
            throw new InvalidOperationException(
                "Only published expeditions can be closed.");

        Status = ExpeditionStatus.Closed;
        IsPublished = false;

        Touch();
    }

    public void Cancel()
    {
        if (Status is
            ExpeditionStatus.Completed or
            ExpeditionStatus.Cancelled)
        {
            throw new InvalidOperationException(
                "This expedition cannot be cancelled.");
        }

        Status = ExpeditionStatus.Cancelled;
        IsPublished = false;

        Touch();
    }

    public void Complete()
    {
        if (Status != ExpeditionStatus.InProgress)
            throw new InvalidOperationException(
                "Only in-progress expeditions can be completed.");

        Status = ExpeditionStatus.Completed;
        IsPublished = false;

        Touch();
    }

    //public bool HasAvailableSpot()
    //{
    //    return ConfirmedParticipants < Capacity;
    //}
}