using MediatR;

namespace TaskManagement.Application.Common;

/// <summary>
/// Base interface for CQRS commands
/// </summary>
public interface ICommand : IRequest<Result>
{
}

public interface ICommand<TResponse> : IRequest<Result<TResponse>>
{
}
