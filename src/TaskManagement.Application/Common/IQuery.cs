using TaskManagement.Application.Common;
using MediatR;

namespace TaskManagement.Application.Common;

/// <summary>
/// Base interface for CQRS queries
/// </summary>
public interface IQuery<TResponse> : IRequest<Result<TResponse>>
{
}
