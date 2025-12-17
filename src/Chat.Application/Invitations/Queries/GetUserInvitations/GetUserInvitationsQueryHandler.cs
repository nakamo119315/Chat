using Chat.Application.Common.Interfaces;
using Chat.Application.Common.Models;
using Chat.Domain.Interfaces;
using MediatR;

namespace Chat.Application.Invitations.Queries.GetUserInvitations;

public class GetUserInvitationsQueryHandler : IRequestHandler<GetUserInvitationsQuery, IEnumerable<InvitationDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public GetUserInvitationsQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<IEnumerable<InvitationDto>> Handle(GetUserInvitationsQuery request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.UserId.HasValue)
        {
            return Enumerable.Empty<InvitationDto>();
        }

        var invitations = await _unitOfWork.Invitations.GetUserInvitationsAsync(
            _currentUserService.UserId.Value,
            request.Status,
            cancellationToken);

        return invitations.Select(InvitationDto.FromEntity);
    }
}
