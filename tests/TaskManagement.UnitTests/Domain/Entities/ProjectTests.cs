using FluentAssertions;
using Xunit;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;
using TaskManagement.Domain.ValueObjects;

namespace TaskManagement.UnitTests.Domain.Entities;

/// <summary>
/// Unit tests for Project entity following TDD principles
/// Tests business logic and invariants
/// </summary>
public class ProjectTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateProject()
    {
        // Arrange
        var name = "Test Project";
        var description = "Test Description";
        var timeline = DateRange.Create(DateTime.UtcNow, DateTime.UtcNow.AddDays(30));
        var ownerId = Guid.NewGuid();

        // Act
        var project = Project.Create(name, description, timeline, ownerId);

        // Assert
        project.Should().NotBeNull();
        project.Name.Should().Be(name);
        project.Description.Should().Be(description);
        project.Timeline.Should().Be(timeline);
        project.OwnerId.Should().Be(ownerId);
        project.Id.Should().NotBeEmpty();
        project.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void Create_WithEmptyName_ShouldThrowException()
    {
        // Arrange
        var timeline = DateRange.Create(DateTime.UtcNow, DateTime.UtcNow.AddDays(30));
        var ownerId = Guid.NewGuid();

        // Act & Assert
        var act = () => Project.Create("", "Description", timeline, ownerId);
        act.Should().Throw<ArgumentException>()
            .WithMessage("*name*");
    }

    [Fact]
    public void Create_WithEmptyOwnerId_ShouldThrowException()
    {
        // Arrange
        var timeline = DateRange.Create(DateTime.UtcNow, DateTime.UtcNow.AddDays(30));

        // Act & Assert
        var act = () => Project.Create("Test", "Description", timeline, Guid.Empty);
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Owner ID*");
    }

    [Fact]
    public void AddTask_WithValidData_ShouldAddTaskToProject()
    {
        // Arrange
        var project = CreateValidProject();
        var taskTitle = "Test Task";
        var taskDescription = "Task Description";
        var priority = TaskPriority.High;
        var dueDate = DateTime.UtcNow.AddDays(7);

        // Act
        var task = project.AddTask(taskTitle, taskDescription, priority, dueDate);

        // Assert
        task.Should().NotBeNull();
        task.Title.Should().Be(taskTitle);
        task.Description.Should().Be(taskDescription);
        task.Priority.Should().Be(priority);
        task.DueDate.Should().Be(dueDate);
        project.Tasks.Should().Contain(task);
    }

    [Fact]
    public void GetCompletionPercentage_WithNoTasks_ShouldReturnZero()
    {
        // Arrange
        var project = CreateValidProject();

        // Act
        var percentage = project.GetCompletionPercentage();

        // Assert
        percentage.Should().Be(0);
    }

    [Fact]
    public void GetCompletionPercentage_WithCompletedTasks_ShouldReturnCorrectPercentage()
    {
        // Arrange
        var project = CreateValidProject();
        var task1 = project.AddTask("Task 1", "Desc", TaskPriority.Medium, null);
        var task2 = project.AddTask("Task 2", "Desc", TaskPriority.Medium, null);
        
        task1.Complete();

        // Act
        var percentage = project.GetCompletionPercentage();

        // Assert
        percentage.Should().Be(50);
    }

    [Fact]
    public void UpdateDetails_WithValidData_ShouldUpdateProject()
    {
        // Arrange
        var project = CreateValidProject();
        var newName = "Updated Name";
        var newDescription = "Updated Description";
        var newTimeline = DateRange.Create(DateTime.UtcNow, DateTime.UtcNow.AddDays(60));

        // Act
        project.UpdateDetails(newName, newDescription, newTimeline);

        // Assert
        project.Name.Should().Be(newName);
        project.Description.Should().Be(newDescription);
        project.Timeline.Should().Be(newTimeline);
        project.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void RemoveTask_WithExistingTask_ShouldMarkTaskAsDeleted()
    {
        // Arrange
        var project = CreateValidProject();
        var task = project.AddTask("Task", "Desc", TaskPriority.Low, null);

        // Act
        project.RemoveTask(task.Id);

        // Assert
        task.IsDeleted.Should().BeTrue();
    }

    [Fact]
    public void RemoveTask_WithNonExistentTask_ShouldThrowException()
    {
        // Arrange
        var project = CreateValidProject();
        var nonExistentId = Guid.NewGuid();

        // Act & Assert
        var act = () => project.RemoveTask(nonExistentId);
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*not found*");
    }

    private static Project CreateValidProject()
    {
        var timeline = DateRange.Create(DateTime.UtcNow, DateTime.UtcNow.AddDays(30));
        return Project.Create("Test Project", "Description", timeline, Guid.NewGuid());
    }
}
