using TaskManagement.Application.Common;
using TaskManagement.Application.DTOs;

namespace TaskManagement.Application.Features.Projects.Queries;

/// <summary>
/// Query to get all projects
/// </summary>
public record GetAllProjectsQuery : IQuery<List<ProjectDto>>;
