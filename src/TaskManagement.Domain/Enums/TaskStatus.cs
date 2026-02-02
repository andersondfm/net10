namespace TaskManagement.Domain.Enums;

/// <summary>
/// Represents the current status of a task
/// </summary>
public enum TaskStatus
{
    Pending = 1,
    InProgress = 2,
    Completed = 3,
    Cancelled = 4,
    OnHold = 5
}
