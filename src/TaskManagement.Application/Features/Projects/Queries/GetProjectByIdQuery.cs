using TaskManagement.Application.Common;
using TaskManagement.Application.DTOs;

namespace TaskManagement.Application.Features.Projects.Queries;

/// <summary>
/// Query to get a project by ID
/// </summary>
public record GetProjectByIdQuery(Guid ProjectId) : IQuery<ProjectDto>;
