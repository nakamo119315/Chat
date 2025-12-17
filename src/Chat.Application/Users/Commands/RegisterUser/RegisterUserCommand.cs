using Chat.Application.Common.Models;
using MediatR;

namespace Chat.Application.Users.Commands.RegisterUser;

public record RegisterUserCommand(
    string Email,
    string Password,
    string UserName,
    string DisplayName,
    string? ProfileImageUrl = null
) : IRequest<Result<UserDto>>;
