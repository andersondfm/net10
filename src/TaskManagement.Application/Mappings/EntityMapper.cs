using TaskManagement.Application.DTOs;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Mappings;

/// <summary>
/// Manual mapping between domain entities and DTOs
/// </summary>
public static class EntityMapper
{
    public static ProjectDto ToDto(this Project project) => new()
    {
        Id = project.Id,
        Name = project.Name,
        Description = project.Description,
        StartDate = project.Timeline.StartDate,
        EndDate = project.Timeline.EndDate,
        OwnerId = project.OwnerId,
        CompletionPercentage = project.GetCompletionPercentage(),
        IsOverdue = project.IsOverdue(),
        CreatedAt = project.CreatedAt,
        UpdatedAt = project.UpdatedAt,
        Tasks = project.Tasks.Select(ToDto).ToList()
    };

    public static TaskDto ToDto(this ProjectTask task) => new()
    {
        Id = task.Id,
        Title = task.Title,
        Description = task.Description,
        Priority = task.Priority,
        Status = task.Status,
        ProjectId = task.ProjectId,
        AssignedToUserId = task.AssignedToUserId,
        DueDate = task.DueDate,
        CompletedAt = task.CompletedAt,
        IsOverdue = task.IsOverdue(),
        CreatedAt = task.CreatedAt
    };

    public static UserDto ToDto(this User user) => new()
    {
        Id = user.Id,
        Name = user.Name,
        Email = user.Email.Value,
        Role = user.Role,
        IsActive = user.IsActive,
        CreatedAt = user.CreatedAt
    };

    public static List<ProjectDto> ToDtoList(this IEnumerable<Project> projects) =>
        projects.Select(ToDto).ToList();
}
