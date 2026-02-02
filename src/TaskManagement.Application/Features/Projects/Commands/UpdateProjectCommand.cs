using TaskManagement.Application.Common;

namespace TaskManagement.Application.Features.Projects.Commands;

public record UpdateProjectCommand(
    Guid ProjectId,
    string Name,
    string Description,
    DateTime StartDate,
    DateTime EndDate
) : ICommand;
