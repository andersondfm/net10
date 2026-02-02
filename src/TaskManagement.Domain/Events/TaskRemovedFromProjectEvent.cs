using TaskManagement.Domain.Common;

namespace TaskManagement.Domain.Events;

public sealed class TaskRemovedFromProjectEvent : DomainEvent
{
    public Guid ProjectId { get; }
    public Guid TaskId { get; }

    public TaskRemovedFromProjectEvent(Guid projectId, Guid taskId)
    {
        ProjectId = projectId;
        TaskId = taskId;
    }
}
