using TaskManagement.Domain.Common;

namespace TaskManagement.Domain.Events;

public sealed class TaskAddedToProjectEvent : DomainEvent
{
    public Guid ProjectId { get; }
    public Guid TaskId { get; }
    public string TaskTitle { get; }

    public TaskAddedToProjectEvent(Guid projectId, Guid taskId, string taskTitle)
    {
        ProjectId = projectId;
        TaskId = taskId;
        TaskTitle = taskTitle;
    }
}
