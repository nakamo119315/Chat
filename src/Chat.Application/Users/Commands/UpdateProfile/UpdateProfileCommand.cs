using Chat.Application.Common.Models;
using MediatR;

namespace Chat.Application.Users.Commands.UpdateProfile;

public record UpdateProfileCommand(
    Guid UserId,
    string DisplayName,
    string? ProfileImageUrl
) : IRequest<Result<UserDto>>;
