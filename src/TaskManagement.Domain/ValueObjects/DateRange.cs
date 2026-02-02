using TaskManagement.Domain.Common;

namespace TaskManagement.Domain.ValueObjects;

/// <summary>
/// Value Object representing a date range
/// </summary>
public sealed class DateRange : ValueObject
{
    public DateTime StartDate { get; }
    public DateTime EndDate { get; }

    private DateRange(DateTime startDate, DateTime endDate)
    {
        StartDate = startDate;
        EndDate = endDate;
    }

    public static DateRange Create(DateTime startDate, DateTime endDate)
    {
        if (endDate < startDate)
            throw new ArgumentException("End date cannot be before start date");

        return new DateRange(startDate, endDate);
    }

    public int DurationInDays => (EndDate - StartDate).Days;

    public bool IsOverdue => DateTime.UtcNow > EndDate;

    public bool Contains(DateTime date) => date >= StartDate && date <= EndDate;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return StartDate;
        yield return EndDate;
    }
}
