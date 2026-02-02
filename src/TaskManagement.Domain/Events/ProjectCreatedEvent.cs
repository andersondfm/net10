using TaskManagement.Domain.Common;

namespace TaskManagement.Domain.Events;

/// <summary>
/// Domain event raised when a project is created
/// </summary>
public sealed class ProjectCreatedEvent : DomainEvent
{
    public Guid ProjectId { get; }
    public string ProjectName { get; }
    public Guid OwnerId { get; }

    public ProjectCreatedEvent(Guid projectId, string projectName, Guid ownerId)
    {
        ProjectId = projectId;
        ProjectName = projectName;
        OwnerId = ownerId;
    }
}
