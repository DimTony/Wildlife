namespace Application.Features.Auth.DTOs;
public record DisableMfaRequest(string Code)
{
    public static DisableMfaRequest Create(string code) => new(code);
}
