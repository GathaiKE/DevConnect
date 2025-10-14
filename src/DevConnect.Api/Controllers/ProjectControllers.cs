using DevConnect.Application.Commands.Projects;
using DevConnect.Application.DTOs;
using DevConnect.Application.Queries.Projects;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DevConnect.Api.Controllers;


[ApiController]
[Route("api/[controller]")]
public class ProjectsController: ControllerBase
{
    private readonly IMediator _mediator;

    public ProjectsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> CreateProject([FromBody] CreateProjectCommand cmd)
    {
        return Ok(await _mediator.Send(cmd));
    }


    [Authorize]
    [HttpPatch("{id:guid}")]
    public async Task<IActionResult> UpdateProject(Guid id, [FromBody] UpdateProjectCommand cmd)
    {
        if (id == Guid.Empty)
        {
            return BadRequest("A valid project Id is required");
        }
        cmd.Id = id;
        return Ok(await _mediator.Send(cmd));
    }

    
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> ListProjects([FromQuery] ListProjectsQuery query)
    {
        return Ok(await _mediator.Send(query));
    }


    [Authorize]
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> RetrieveProject(Guid id)
    {
        if (id == Guid.Empty)
            return BadRequest("A valid Id must be provided");

        ProjectReadDTO? project = await _mediator.Send(new RetrieveProjectQuery(id));
        if (project == null) return NotFound("Project not found");

        return Ok(project);
    }


    [Authorize]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteProject(Guid id)
    {
        if (id == Guid.Empty)
            return BadRequest("A valid project id is required");
        Unit? result = await _mediator.Send(new DeleteProjectCommmand(id));
        if (result is null)
        {
            return NotFound("Project not found");
        }

        return Ok(result);
    }
}