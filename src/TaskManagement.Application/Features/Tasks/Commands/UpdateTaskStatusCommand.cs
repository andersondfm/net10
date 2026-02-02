using TaskManagement.Application.Common;
using TaskManagement.Domain.Enums;

namespace TaskManagement.Application.Features.Tasks.Commands;

public record UpdateTaskStatusCommand(
    Guid TaskId,
    Domain.Enums.TaskStatus NewStatus
) : ICommand;
