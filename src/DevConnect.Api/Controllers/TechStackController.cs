using DevConnect.Application.Commands.TechStacks;
using DevConnect.Application.DTOs;
using DevConnect.Application.Queries.TechStacks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DevConnect.Api.Controllers;


[ApiController]
[Route("api/[controller]")]
public class TechStacksController: ControllerBase
{
    private readonly IMediator _mediator;

    public TechStacksController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> CreateTechStack([FromBody] CreateTechStackCommand cmd)
    {
        return Ok(await _mediator.Send(cmd));
    }


    [Authorize]
    [HttpPatch("{id:guid}")]
    public async Task<IActionResult> UpdateTechStack(Guid id, [FromBody] UpdateTechStackCommand cmd)
    {
        if (id == Guid.Empty)
        {
            return BadRequest("A valid TechStack Id is required");
        }
        cmd.Id = id;
        return Ok(await _mediator.Send(cmd));
    }

    
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> ListTechStacks([FromQuery] ListTechStacksQuery query)
    {
        return Ok(await _mediator.Send(query));
    }


    [Authorize]
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> RetrieveTechStack(Guid id)
    {
        if (id == Guid.Empty)
            return BadRequest("A valid Id must be provided");

        TechStackReadDTO? TechStack = await _mediator.Send(new RetrieveTechStackQuery(id));
        if (TechStack == null) return NotFound("TechStack not found");

        return Ok(TechStack);
    }


    [Authorize]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteTechStack(Guid id)
    {
        if (id == Guid.Empty)
            return BadRequest("A valid TechStack id is required");
        Unit? result = await _mediator.Send(new DeleteTechStackCommand(id));
        if (result is null)
        {
            return NotFound("TechStack not found");
        }

        return Ok(result);
    }
}