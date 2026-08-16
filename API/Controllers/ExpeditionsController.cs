using Application.Features.Auth.DTOs;
using Application.Features.Onboarding.Commands;
using Application.Features.Onboarding.DTOs;
using Domain.Common;
using Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExpeditionsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ExpeditionsController(IMediator mediator) => _mediator = mediator;

    //[HttpPost("Create")]
    //[Authorize(Policy = Permissions.CreateExpedition)]
    //public async Task<ActionResult<Result<MessageResponse>>> Create(
    //    CreateExpeditionRequest request)
    //{
    //    var result = await _mediator.Send(
    //        new CreateExpeditionCommand(
    //            request.Name,
    //            request.Description));

    //    return result.ToHttpResponse(this);
    //}

}
