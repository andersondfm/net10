using MediatR;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Application.Features.Projects.Commands;
using TaskManagement.Application.Features.Projects.Queries;

namespace TaskManagement.API.Controllers;

/// <summary>
/// API Controller for managing projects
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ProjectsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<ProjectsController> _logger;

    public ProjectsController(IMediator mediator, ILogger<ProjectsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Get all projects
    /// </summary>
    /// <returns>List of all projects</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        _logger.LogInformation("Getting all projects");
        var query = new GetAllProjectsQuery();
        var result = await _mediator.Send(query);

        if (result.IsSuccess)
            return Ok(result.Data);

        return BadRequest(result.ErrorMessage);
    }

    /// <summary>
    /// Get a project by ID
    /// </summary>
    /// <param name="id">Project ID</param>
    /// <returns>Project details</returns>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id)
    {
        _logger.LogInformation("Getting project {ProjectId}", id);
        var query = new GetProjectByIdQuery(id);
        var result = await _mediator.Send(query);

        if (result.IsSuccess)
            return Ok(result.Data);

        return NotFound(result.ErrorMessage);
    }

    /// <summary>
    /// Create a new project
    /// </summary>
    /// <param name="command">Project creation details</param>
    /// <returns>Created project ID</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateProjectCommand command)
    {
        _logger.LogInformation("Creating new project: {ProjectName}", command.Name);
        var result = await _mediator.Send(command);

        if (result.IsSuccess)
            return CreatedAtAction(nameof(GetById), new { id = result.Data }, result.Data);

        var errors = result.Errors.Any() ? result.Errors : new List<string> { result.ErrorMessage! };
        return BadRequest(new { errors });
    }

    /// <summary>
    /// Update an existing project
    /// </summary>
    /// <param name="id">Project ID</param>
    /// <param name="command">Project update details</param>
    /// <returns>No content on success</returns>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProjectCommand command)
    {
        if (id != command.ProjectId)
            return BadRequest("ID mismatch");

        _logger.LogInformation("Updating project {ProjectId}", id);
        var result = await _mediator.Send(command);

        if (result.IsSuccess)
            return NoContent();

        return result.ErrorMessage!.Contains("not found") ? NotFound(result.ErrorMessage) : BadRequest(result.ErrorMessage);
    }

    /// <summary>
    /// Delete a project
    /// </summary>
    /// <param name="id">Project ID</param>
    /// <returns>No content on success</returns>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        _logger.LogInformation("Deleting project {ProjectId}", id);
        var command = new DeleteProjectCommand(id);
        var result = await _mediator.Send(command);

        if (result.IsSuccess)
            return NoContent();

        return NotFound(result.ErrorMessage);
    }
}
