using MediatR;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Application.Features.Tasks.Commands;

namespace TaskManagement.API.Controllers;

/// <summary>
/// API Controller for managing tasks
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class TasksController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<TasksController> _logger;

    public TasksController(IMediator mediator, ILogger<TasksController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Add a task to a project
    /// </summary>
    /// <param name="command">Task details</param>
    /// <returns>Created task ID</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AddTask([FromBody] AddTaskToProjectCommand command)
    {
        _logger.LogInformation("Adding task to project {ProjectId}", command.ProjectId);
        var result = await _mediator.Send(command);

        if (result.IsSuccess)
            return CreatedAtAction("GetById", "Projects", new { id = command.ProjectId }, result.Data);

        var errors = result.Errors.Any() ? result.Errors : new List<string> { result.ErrorMessage! };
        return BadRequest(new { errors });
    }

    /// <summary>
    /// Update task status
    /// </summary>
    /// <param name="id">Task ID</param>
    /// <param name="command">Status update details</param>
    /// <returns>No content on success</returns>
    [HttpPatch("{id:guid}/status")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateTaskStatusCommand command)
    {
        if (id != command.TaskId)
            return BadRequest("ID mismatch");

        _logger.LogInformation("Updating task {TaskId} status to {Status}", id, command.NewStatus);
        var result = await _mediator.Send(command);

        if (result.IsSuccess)
            return NoContent();

        return result.ErrorMessage!.Contains("not found") ? NotFound(result.ErrorMessage) : BadRequest(result.ErrorMessage);
    }
}
