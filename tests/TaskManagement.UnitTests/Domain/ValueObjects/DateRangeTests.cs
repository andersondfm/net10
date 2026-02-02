using FluentAssertions;
using Xunit;
using TaskManagement.Domain.ValueObjects;

namespace TaskManagement.UnitTests.Domain.ValueObjects;

/// <summary>
/// Unit tests for DateRange value object
/// </summary>
public class DateRangeTests
{
    [Fact]
    public void Create_WithValidDates_ShouldCreateDateRange()
    {
        // Arrange
        var startDate = DateTime.UtcNow;
        var endDate = startDate.AddDays(30);

        // Act
        var dateRange = DateRange.Create(startDate, endDate);

        // Assert
        dateRange.Should().NotBeNull();
        dateRange.StartDate.Should().Be(startDate);
        dateRange.EndDate.Should().Be(endDate);
    }

    [Fact]
    public void Create_WithEndDateBeforeStartDate_ShouldThrowException()
    {
        // Arrange
        var startDate = DateTime.UtcNow;
        var endDate = startDate.AddDays(-1);

        // Act & Assert
        var act = () => DateRange.Create(startDate, endDate);
        act.Should().Throw<ArgumentException>()
            .WithMessage("*End date cannot be before start date*");
    }

    [Fact]
    public void DurationInDays_ShouldReturnCorrectDuration()
    {
        // Arrange
        var startDate = new DateTime(2024, 1, 1);
        var endDate = new DateTime(2024, 1, 31);
        var dateRange = DateRange.Create(startDate, endDate);

        // Act
        var duration = dateRange.DurationInDays;

        // Assert
        duration.Should().Be(30);
    }

    [Fact]
    public void IsOverdue_WhenPastEndDate_ShouldReturnTrue()
    {
        // Arrange
        var startDate = DateTime.UtcNow.AddDays(-30);
        var endDate = DateTime.UtcNow.AddDays(-1);
        var dateRange = DateRange.Create(startDate, endDate);

        // Act
        var isOverdue = dateRange.IsOverdue;

        // Assert
        isOverdue.Should().BeTrue();
    }

    [Fact]
    public void Contains_WhenDateIsWithinRange_ShouldReturnTrue()
    {
        // Arrange
        var startDate = new DateTime(2024, 1, 1);
        var endDate = new DateTime(2024, 1, 31);
        var dateRange = DateRange.Create(startDate, endDate);
        var testDate = new DateTime(2024, 1, 15);

        // Act
        var contains = dateRange.Contains(testDate);

        // Assert
        contains.Should().BeTrue();
    }

    [Fact]
    public void Equality_WithSameDates_ShouldBeEqual()
    {
        // Arrange
        var startDate = DateTime.UtcNow;
        var endDate = startDate.AddDays(30);
        var dateRange1 = DateRange.Create(startDate, endDate);
        var dateRange2 = DateRange.Create(startDate, endDate);

        // Act & Assert
        dateRange1.Should().Be(dateRange2);
        (dateRange1 == dateRange2).Should().BeTrue();
    }
}
