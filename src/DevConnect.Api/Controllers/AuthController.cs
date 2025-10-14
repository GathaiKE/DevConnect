using DevConnect.Application.Commands.Auth;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace DevConnect.Api.Controllers;

[ApiController]
[Route("api/[controller]")]

public class AuthController: ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }


    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginCommand cmd)
    {
        LoginSuccessDTO? dto = await _mediator.Send(cmd);
        if (dto is null)
            return Unauthorized("Failed to login with the provided credentials");
        return Ok(dto);
    }
}