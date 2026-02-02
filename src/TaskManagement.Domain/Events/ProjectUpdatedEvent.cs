using TaskManagement.Domain.Common;

namespace TaskManagement.Domain.Events;

public sealed class ProjectUpdatedEvent : DomainEvent
{
    public Guid ProjectId { get; }
    public string ProjectName { get; }

    public ProjectUpdatedEvent(Guid projectId, string projectName)
    {
        ProjectId = projectId;
        ProjectName = projectName;
    }
}
