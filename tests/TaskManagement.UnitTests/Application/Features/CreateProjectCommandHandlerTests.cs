using FluentAssertions;
using Moq;
using Xunit;
using TaskManagement.Application.Features.Projects.Commands;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Interfaces;
using TaskManagement.Domain.ValueObjects;

namespace TaskManagement.UnitTests.Application.Features.Projects;

/// <summary>
/// Unit tests for CreateProjectCommandHandler
/// </summary>
public class CreateProjectCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<IProjectRepository> _projectRepositoryMock;
    private readonly CreateProjectCommandHandler _handler;

    public CreateProjectCommandHandlerTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _userRepositoryMock = new Mock<IUserRepository>();
        _projectRepositoryMock = new Mock<IProjectRepository>();

        _unitOfWorkMock.Setup(x => x.Users).Returns(_userRepositoryMock.Object);
        _unitOfWorkMock.Setup(x => x.Projects).Returns(_projectRepositoryMock.Object);

        _handler = new CreateProjectCommandHandler(_unitOfWorkMock.Object);
    }

    [Fact]
    public async Task Handle_WithValidCommand_ShouldCreateProject()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var command = new CreateProjectCommand(
            "Test Project",
            "Description",
            DateTime.UtcNow,
            DateTime.UtcNow.AddDays(30),
            ownerId
        );

        _userRepositoryMock
            .Setup(x => x.ExistsAsync(ownerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        _projectRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<Project>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Project p, CancellationToken _) => p);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeEmpty();
        _projectRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Project>(), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithNonExistentOwner_ShouldReturnFailure()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var command = new CreateProjectCommand(
            "Test Project",
            "Description",
            DateTime.UtcNow,
            DateTime.UtcNow.AddDays(30),
            ownerId
        );

        _userRepositoryMock
            .Setup(x => x.ExistsAsync(ownerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Contain("not found");
        _projectRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Project>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
