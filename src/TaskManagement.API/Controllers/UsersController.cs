using MediatR;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Application.Features.Users.Commands;

namespace TaskManagement.API.Controllers;

/// <summary>
/// API Controller for managing users
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<UsersController> _logger;

    public UsersController(IMediator mediator, ILogger<UsersController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Create a new user
    /// </summary>
    /// <param name="command">User creation details</param>
    /// <returns>Created user ID</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateUserCommand command)
    {
        _logger.LogInformation("Creating new user: {UserName}", command.Name);
        var result = await _mediator.Send(command);

        if (result.IsSuccess)
            return Created($"/api/users/{result.Data}", result.Data);

        var errors = result.Errors.Any() ? result.Errors : new List<string> { result.ErrorMessage! };
        return BadRequest(new { errors });
    }
}
