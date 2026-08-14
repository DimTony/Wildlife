namespace Application.Interfaces;

public interface IUserContext
{
    Guid? UserId { get; }

    string Email { get; }

    string IpAddress { get; }
}