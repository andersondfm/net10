using TaskManagement.Application.Common;

namespace TaskManagement.Application.Features.Users.Commands;

public record CreateUserCommand(
    string Name,
    string Email,
    string Role
) : ICommand<Guid>;
