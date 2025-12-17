using Chat.Application.Common.Models;
using MediatR;

namespace Chat.Application.Users.Queries.SearchUsers;

public record SearchUsersQuery(string SearchTerm) : IRequest<IEnumerable<UserDto>>;
