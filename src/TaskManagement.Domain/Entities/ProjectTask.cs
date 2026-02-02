using TaskManagement.Domain.Common;
using TaskManagement.Domain.Enums;
using TaskManagement.Domain.Events;

namespace TaskManagement.Domain.Entities;

/// <summary>
/// Task Entity following DDD principles
/// Represents a single work item within a project
/// </summary>
public class ProjectTask : EntityBase
{
    public string Title { get; private set; }
    public string Description { get; private set; }
    public TaskPriority Priority { get; private set; }
    public Enums.TaskStatus Status { get; private set; }
    public Guid ProjectId { get; private set; }
    public Guid? AssignedToUserId { get; private set; }
    public DateTime? DueDate { get; private set; }
    public DateTime? CompletedAt { get; private set; }

    // Navigation property
    public Project Project { get; private set; } = null!;

    // Private constructor for EF Core
    private ProjectTask() 
    {
        Title = string.Empty;
        Description = string.Empty;
    }

    private ProjectTask(string title, string description, TaskPriority priority, Guid projectId, DateTime? dueDate)
    {
        Title = title;
        Description = description;
        Priority = priority;
        Status = Enums.TaskStatus.Pending;
        ProjectId = projectId;
        DueDate = dueDate;
    }

    public static ProjectTask Create(string title, string description, TaskPriority priority, Guid projectId, DateTime? dueDate)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Task title cannot be empty", nameof(title));

        if (projectId == Guid.Empty)
            throw new ArgumentException("Project ID cannot be empty", nameof(projectId));

        return new ProjectTask(title, description, priority, projectId, dueDate);
    }

    public void UpdateDetails(string title, string description, TaskPriority priority, DateTime? dueDate)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Task title cannot be empty", nameof(title));

        Title = title;
        Description = description;
        Priority = priority;
        DueDate = dueDate;
        SetUpdatedAt();
    }

    public void AssignTo(Guid userId)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("User ID cannot be empty", nameof(userId));

        AssignedToUserId = userId;
        SetUpdatedAt();
    }

    public void Unassign()
    {
        AssignedToUserId = null;
        SetUpdatedAt();
    }

    public void ChangeStatus(Enums.TaskStatus newStatus)
    {
        if (Status == newStatus)
            return;

        var oldStatus = Status;
        Status = newStatus;

        if (newStatus == Enums.TaskStatus.Completed)
            CompletedAt = DateTime.UtcNow;
        else if (oldStatus == Enums.TaskStatus.Completed)
            CompletedAt = null;

        SetUpdatedAt();
    }

    public void Start()
    {
        if (Status != Enums.TaskStatus.Pending)
            throw new InvalidOperationException("Only pending tasks can be started");

        ChangeStatus(Enums.TaskStatus.InProgress);
    }

    public void Complete()
    {
        if (Status == Enums.TaskStatus.Completed)
            throw new InvalidOperationException("Task is already completed");

        if (Status == Enums.TaskStatus.Cancelled)
            throw new InvalidOperationException("Cannot complete a cancelled task");

        ChangeStatus(Enums.TaskStatus.Completed);
    }

    public void Cancel()
    {
        if (Status == Enums.TaskStatus.Completed)
            throw new InvalidOperationException("Cannot cancel a completed task");

        ChangeStatus(Enums.TaskStatus.Cancelled);
    }

    public bool IsOverdue()
    {
        return DueDate.HasValue 
            && DateTime.UtcNow > DueDate.Value 
            && Status != Enums.TaskStatus.Completed 
            && Status != Enums.TaskStatus.Cancelled;
    }
}
