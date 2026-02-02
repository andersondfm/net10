using MediatR;
using TaskManagement.Application.Common;
using TaskManagement.Domain.Interfaces;

namespace TaskManagement.Application.Features.Tasks.Commands;

public class AddTaskToProjectCommandHandler : IRequestHandler<AddTaskToProjectCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;

    public AddTaskToProjectCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(AddTaskToProjectCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var project = await _unitOfWork.Projects.GetByIdAsync(request.ProjectId, cancellationToken);
            
            if (project == null)
                return Result<Guid>.Failure($"Project with ID {request.ProjectId} not found");

            var task = project.AddTask(request.Title, request.Description, request.Priority, request.DueDate);

            await _unitOfWork.Projects.UpdateAsync(project, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<Guid>.Success(task.Id);
        }
        catch (Exception ex)
        {
            return Result<Guid>.Failure($"Error adding task: {ex.Message}");
        }
    }
}
