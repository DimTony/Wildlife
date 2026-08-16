using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Auth.DTOs;

public record AuthLoginRequest(string Email, string Password)
{
    public static AuthLoginRequest Create(string email, string password) => new(email, password);
}
