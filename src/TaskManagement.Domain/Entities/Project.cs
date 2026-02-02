using TaskManagement.Domain.Common;
using TaskManagement.Domain.Enums;
using TaskManagement.Domain.Events;
using TaskManagement.Domain.ValueObjects;

namespace TaskManagement.Domain.Entities;

/// <summary>
/// Project Aggregate Root following DDD principles
/// Manages a collection of tasks and maintains consistency
/// </summary>
public class Project : AggregateRoot
{
    private readonly List<ProjectTask> _tasks = new();

    public string Name { get; private set; }
    public string Description { get; private set; }
    public DateRange Timeline { get; private set; }
    public Guid OwnerId { get; private set; }
    public IReadOnlyCollection<ProjectTask> Tasks => _tasks.AsReadOnly();

    // Private constructor for EF Core
    private Project() 
    {
        Name = string.Empty;
        Description = string.Empty;
        Timeline = null!;
    }

    private Project(string name, string description, DateRange timeline, Guid ownerId)
    {
        Name = name;
        Description = description;
        Timeline = timeline;
        OwnerId = ownerId;

        AddDomainEvent(new ProjectCreatedEvent(Id, name, ownerId));
    }

    public static Project Create(string name, string description, DateRange timeline, Guid ownerId)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Project name cannot be empty", nameof(name));

        if (ownerId == Guid.Empty)
            throw new ArgumentException("Owner ID cannot be empty", nameof(ownerId));

        return new Project(name, description, timeline, ownerId);
    }

    public void UpdateDetails(string name, string description, DateRange timeline)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Project name cannot be empty", nameof(name));

        Name = name;
        Description = description;
        Timeline = timeline;
        SetUpdatedAt();

        AddDomainEvent(new ProjectUpdatedEvent(Id, name));
    }

    public ProjectTask AddTask(string title, string description, TaskPriority priority, DateTime? dueDate)
    {
        var task = ProjectTask.Create(title, description, priority, Id, dueDate);
        _tasks.Add(task);
        SetUpdatedAt();

        AddDomainEvent(new TaskAddedToProjectEvent(Id, task.Id, title));
        return task;
    }

    public void RemoveTask(Guid taskId)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == taskId);
        if (task == null)
            throw new InvalidOperationException($"Task with ID {taskId} not found in project");

        task.MarkAsDeleted();
        SetUpdatedAt();

        AddDomainEvent(new TaskRemovedFromProjectEvent(Id, taskId));
    }

    public int GetCompletionPercentage()
    {
        var activeTasks = _tasks.Where(t => !t.IsDeleted).ToList();
        if (!activeTasks.Any())
            return 0;

        var completedTasks = activeTasks.Count(t => t.Status == Enums.TaskStatus.Completed);
        return (int)((completedTasks / (double)activeTasks.Count) * 100);
    }

    public bool IsOverdue()
    {
        return Timeline.IsOverdue && GetCompletionPercentage() < 100;
    }
}
