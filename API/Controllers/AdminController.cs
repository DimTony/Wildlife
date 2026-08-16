using Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

public class AdminController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminController(IMediator mediator) => _mediator = mediator;

    //[Authorize(
    //AuthenticationSchemes = "AccessToken",
    //Roles = Roles.SuperAdmin)]
    //[HttpPost]
    //public async Task<IActionResult> CreateAdmin(...)
    //{
    //}

}
