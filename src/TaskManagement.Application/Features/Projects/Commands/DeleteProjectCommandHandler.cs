using MediatR;
using TaskManagement.Application.Common;
using TaskManagement.Domain.Interfaces;

namespace TaskManagement.Application.Features.Projects.Commands;

public class DeleteProjectCommandHandler : IRequestHandler<DeleteProjectCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteProjectCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(DeleteProjectCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var exists = await _unitOfWork.Projects.ExistsAsync(request.ProjectId, cancellationToken);
            
            if (!exists)
                return Result.Failure($"Project with ID {request.ProjectId} not found");

            await _unitOfWork.Projects.DeleteAsync(request.ProjectId, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
        catch (Exception ex)
        {
            return Result.Failure($"Error deleting project: {ex.Message}");
        }
    }
}
