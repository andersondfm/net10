using FluentAssertions;
using Xunit;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;

namespace TaskManagement.UnitTests.Domain.Entities;

/// <summary>
/// Unit tests for ProjectTask entity
/// </summary>
public class ProjectTaskTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateTask()
    {
        // Arrange
        var title = "Test Task";
        var description = "Test Description";
        var priority = TaskPriority.High;
        var projectId = Guid.NewGuid();
        var dueDate = DateTime.UtcNow.AddDays(7);

        // Act
        var task = ProjectTask.Create(title, description, priority, projectId, dueDate);

        // Assert
        task.Should().NotBeNull();
        task.Title.Should().Be(title);
        task.Description.Should().Be(description);
        task.Priority.Should().Be(priority);
        task.ProjectId.Should().Be(projectId);
        task.DueDate.Should().Be(dueDate);
        task.Status.Should().Be(TaskManagement.Domain.Enums.TaskStatus.Pending);
    }

    [Fact]
    public void Create_WithEmptyTitle_ShouldThrowException()
    {
        // Act & Assert
        var act = () => ProjectTask.Create("", "Desc", TaskPriority.Low, Guid.NewGuid(), null);
        act.Should().Throw<ArgumentException>()
            .WithMessage("*title*");
    }

    [Fact]
    public void Start_WhenPending_ShouldChangeStatusToInProgress()
    {
        // Arrange
        var task = CreateValidTask();

        // Act
        task.Start();

        // Assert
        task.Status.Should().Be(TaskManagement.Domain.Enums.TaskStatus.InProgress);
    }

    [Fact]
    public void Complete_WhenInProgress_ShouldChangeStatusToCompleted()
    {
        // Arrange
        var task = CreateValidTask();
        task.Start();

        // Act
        task.Complete();

        // Assert
        task.Status.Should().Be(TaskManagement.Domain.Enums.TaskStatus.Completed);
        task.CompletedAt.Should().NotBeNull();
        task.CompletedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void Complete_WhenAlreadyCompleted_ShouldThrowException()
    {
        // Arrange
        var task = CreateValidTask();
        task.Complete();

        // Act & Assert
        var act = () => task.Complete();
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*already completed*");
    }

    [Fact]
    public void Cancel_WhenPending_ShouldChangeStatusToCancelled()
    {
        // Arrange
        var task = CreateValidTask();

        // Act
        task.Cancel();

        // Assert
        task.Status.Should().Be(TaskManagement.Domain.Enums.TaskStatus.Cancelled);
    }

    [Fact]
    public void Cancel_WhenCompleted_ShouldThrowException()
    {
        // Arrange
        var task = CreateValidTask();
        task.Complete();

        // Act & Assert
        var act = () => task.Cancel();
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*Cannot cancel a completed task*");
    }

    [Fact]
    public void AssignTo_WithValidUserId_ShouldAssignTask()
    {
        // Arrange
        var task = CreateValidTask();
        var userId = Guid.NewGuid();

        // Act
        task.AssignTo(userId);

        // Assert
        task.AssignedToUserId.Should().Be(userId);
    }

    [Fact]
    public void IsOverdue_WhenPastDueDate_ShouldReturnTrue()
    {
        // Arrange
        var task = ProjectTask.Create(
            "Task", 
            "Desc", 
            TaskPriority.High, 
            Guid.NewGuid(), 
            DateTime.UtcNow.AddDays(-1)
        );

        // Act
        var isOverdue = task.IsOverdue();

        // Assert
        isOverdue.Should().BeTrue();
    }

    [Fact]
    public void IsOverdue_WhenCompleted_ShouldReturnFalse()
    {
        // Arrange
        var task = ProjectTask.Create(
            "Task", 
            "Desc", 
            TaskPriority.High, 
            Guid.NewGuid(), 
            DateTime.UtcNow.AddDays(-1)
        );
        task.Complete();

        // Act
        var isOverdue = task.IsOverdue();

        // Assert
        isOverdue.Should().BeFalse();
    }

    private static ProjectTask CreateValidTask()
    {
        return ProjectTask.Create(
            "Test Task",
            "Description",
            TaskPriority.Medium,
            Guid.NewGuid(),
            DateTime.UtcNow.AddDays(7)
        );
    }
}
