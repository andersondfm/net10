using MediatR;
using TaskManagement.Application.Common;
using TaskManagement.Domain.Interfaces;
using TaskManagement.Domain.ValueObjects;

namespace TaskManagement.Application.Features.Projects.Commands;

public class UpdateProjectCommandHandler : IRequestHandler<UpdateProjectCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateProjectCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(UpdateProjectCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var project = await _unitOfWork.Projects.GetByIdAsync(request.ProjectId, cancellationToken);
            
            if (project == null)
                return Result.Failure($"Project with ID {request.ProjectId} not found");

            var timeline = DateRange.Create(request.StartDate, request.EndDate);
            project.UpdateDetails(request.Name, request.Description, timeline);

            await _unitOfWork.Projects.UpdateAsync(project, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
        catch (Exception ex)
        {
            return Result.Failure($"Error updating project: {ex.Message}");
        }
    }
}
