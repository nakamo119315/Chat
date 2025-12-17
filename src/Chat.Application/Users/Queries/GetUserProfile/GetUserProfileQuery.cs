using Chat.Application.Common.Models;
using MediatR;

namespace Chat.Application.Users.Queries.GetUserProfile;

public record GetUserProfileQuery(Guid UserId) : IRequest<UserDto?>;
