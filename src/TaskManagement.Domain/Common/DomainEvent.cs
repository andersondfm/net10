namespace TaskManagement.Domain.Common;

/// <summary>
/// Represents a domain event following DDD patterns
/// </summary>
public interface IDomainEvent
{
    DateTime OccurredOn { get; }
}

public abstract class DomainEvent : IDomainEvent
{
    public DateTime OccurredOn { get; }

    protected DomainEvent()
    {
        OccurredOn = DateTime.UtcNow;
    }
}
