using TaskManagement.Application.Common;
using TaskManagement.Domain.Enums;

namespace TaskManagement.Application.Features.Tasks.Commands;

public record AddTaskToProjectCommand(
    Guid ProjectId,
    string Title,
    string Description,
    TaskPriority Priority,
    DateTime? DueDate
) : ICommand<Guid>;
