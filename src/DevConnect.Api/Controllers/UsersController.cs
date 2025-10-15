using DevConnect.Application.Commands.Users;
using DevConnect.Application.DTOs;
using DevConnect.Application.Queries.Users;
using MediatR;
using Microsoft.AspNetCore.Authorization;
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
        UserDTO? result = await _mediator.Send(command);
        if(result is null)
        {
            return BadRequest("Account with provided email already exists");
        }
        return Ok(result);
    }


    [Authorize]
    [HttpGet]
    public async Task<IActionResult> GetUsers([FromQuery] ListUsers query)
    {
        return Ok(await _mediator.Send(query));
    }

    [Authorize]
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> RetrieveUser(Guid id)
    {
        UserDTO? result = await _mediator.Send(new RetrieveUser(id));

        if (result == null)
            return NotFound("User not found");
        return Ok(result);
    }


    [Authorize]
    [HttpPatch("{id:guid}")]
    public async Task<IActionResult> PatchUser(Guid id, [FromBody] UpdateUserCommand cmd)
    {
        if (id == Guid.Empty)
        {
            return BadRequest("User Id is required");
        }
        cmd.Id = id;
        return Ok(await _mediator.Send(cmd));
    }


    [Authorize]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteUser(Guid id)
    {
        if (id == Guid.Empty)
        {
            return BadRequest("User Id is required");
        }

        return Ok(await _mediator.Send(new DeleteUserCommand(id)));
    }
}