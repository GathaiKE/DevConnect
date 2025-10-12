using DevConnect.Application.Commands.Users;
using DevConnect.Application.Queries.Users;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace DevConnect.Api.Controllers;


[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;

    public UsersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserCommand command)
    {
        return Ok(await _mediator.Send(command));
    }

    [HttpGet]
    public async Task<IActionResult> GetUsers(ListUsers query)
    {
        return Ok(await _mediator.Send(query));
    }
}