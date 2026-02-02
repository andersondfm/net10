using TaskManagement.Application.Common;

namespace TaskManagement.Application.Features.Projects.Commands;

public record DeleteProjectCommand(Guid ProjectId) : ICommand;
