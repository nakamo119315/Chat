using Chat.Application.Common.Models;
using Chat.Domain.Interfaces;
using MediatR;

namespace Chat.Application.Users.Queries.SearchUsers;

public class SearchUsersQueryHandler : IRequestHandler<SearchUsersQuery, IEnumerable<UserDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public SearchUsersQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<UserDto>> Handle(SearchUsersQuery request, CancellationToken cancellationToken)
    {
        var users = await _unitOfWork.Users.SearchAsync(request.SearchTerm, cancellationToken);
        return users.Select(UserDto.FromEntity);
    }
}
