using FluentAssertions;
using Xunit;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net.Http.Json;
using TaskManagement.Application.DTOs;
using TaskManagement.Application.Features.Projects.Commands;
using TaskManagement.Application.Features.Users.Commands;

namespace TaskManagement.IntegrationTests;

/// <summary>
/// Integration tests for Projects API endpoints
/// </summary>
public class ProjectsApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ProjectsApiTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetAll_ShouldReturnProjects()
    {
        // Act
        var response = await _client.GetAsync("/api/projects");

        // Assert
        response.EnsureSuccessStatusCode();
        var projects = await response.Content.ReadFromJsonAsync<List<ProjectDto>>();
        projects.Should().NotBeNull();
    }

    [Fact]
    public async Task CreateProject_WithValidData_ShouldReturnCreated()
    {
        // Arrange - First create a user
        var createUserCommand = new CreateUserCommand("Test Owner", "owner@test.com", "Manager");
        var userResponse = await _client.PostAsJsonAsync("/api/users", createUserCommand);
        var userId = await userResponse.Content.ReadFromJsonAsync<Guid>();

        var command = new CreateProjectCommand(
            "Integration Test Project",
            "Test Description",
            DateTime.UtcNow,
            DateTime.UtcNow.AddDays(30),
            userId
        );

        // Act
        var response = await _client.PostAsJsonAsync("/api/projects", command);

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.Created);
        var projectId = await response.Content.ReadFromJsonAsync<Guid>();
        projectId.Should().NotBeEmpty();
    }

    [Fact]
    public async Task GetById_WithExistingProject_ShouldReturnProject()
    {
        // Arrange - Create a project first
        var createUserCommand = new CreateUserCommand("Test User", "user@test.com", "Developer");
        var userResponse = await _client.PostAsJsonAsync("/api/users", createUserCommand);
        var userId = await userResponse.Content.ReadFromJsonAsync<Guid>();

        var createCommand = new CreateProjectCommand(
            "Test Project",
            "Description",
            DateTime.UtcNow,
            DateTime.UtcNow.AddDays(30),
            userId
        );
        var createResponse = await _client.PostAsJsonAsync("/api/projects", createCommand);
        var projectId = await createResponse.Content.ReadFromJsonAsync<Guid>();

        // Act
        var response = await _client.GetAsync($"/api/projects/{projectId}");

        // Assert
        response.EnsureSuccessStatusCode();
        var project = await response.Content.ReadFromJsonAsync<ProjectDto>();
        project.Should().NotBeNull();
        project!.Name.Should().Be("Test Project");
    }

    [Fact]
    public async Task HealthCheck_ShouldReturnHealthy()
    {
        // Act
        var response = await _client.GetAsync("/health");

        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("Healthy");
    }
}
