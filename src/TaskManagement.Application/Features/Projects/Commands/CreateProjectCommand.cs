using TaskManagement.Application.Common;

namespace TaskManagement.Application.Features.Projects.Commands;

/// <summary>
/// Command to create a new project
/// </summary>
public record CreateProjectCommand(
    string Name,
    string Description,
    DateTime StartDate,
    DateTime EndDate,
    Guid OwnerId
) : ICommand<Guid>;
