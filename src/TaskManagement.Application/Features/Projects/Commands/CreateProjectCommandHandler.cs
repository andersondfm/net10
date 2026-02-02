using MediatR;
using TaskManagement.Application.Common;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Interfaces;
using TaskManagement.Domain.ValueObjects;

namespace TaskManagement.Application.Features.Projects.Commands;

/// <summary>
/// Handler for CreateProjectCommand
/// Demonstrates CQRS Command Handler pattern
/// </summary>
public class CreateProjectCommandHandler : IRequestHandler<CreateProjectCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateProjectCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(CreateProjectCommand request, CancellationToken cancellationToken)
    {
        try
        {
            // Verify owner exists
            var ownerExists = await _unitOfWork.Users.ExistsAsync(request.OwnerId, cancellationToken);
            if (!ownerExists)
                return Result<Guid>.Failure($"User with ID {request.OwnerId} not found");

            // Create value object for timeline
            var timeline = DateRange.Create(request.StartDate, request.EndDate);

            // Create project using factory method (DDD pattern)
            var project = Project.Create(
                request.Name,
                request.Description,
                timeline,
                request.OwnerId
            );

            // Add to repository
            await _unitOfWork.Projects.AddAsync(project, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<Guid>.Success(project.Id);
        }
        catch (Exception ex)
        {
            return Result<Guid>.Failure($"Error creating project: {ex.Message}");
        }
    }
}
