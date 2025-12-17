using Chat.Application.Common.Interfaces;
using Chat.Application.Common.Models;
using Chat.Domain.Interfaces;
using MediatR;

namespace Chat.Application.Messages.Queries.GetRoomMessages;

public class GetRoomMessagesQueryHandler : IRequestHandler<GetRoomMessagesQuery, IEnumerable<MessageDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public GetRoomMessagesQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<IEnumerable<MessageDto>> Handle(GetRoomMessagesQuery request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.UserId.HasValue)
        {
            return Enumerable.Empty<MessageDto>();
        }

        if (!await _unitOfWork.RoomMembers.IsMemberAsync(request.RoomId, _currentUserService.UserId.Value, cancellationToken))
        {
            return Enumerable.Empty<MessageDto>();
        }

        var messages = await _unitOfWork.Messages.GetRoomMessagesAsync(request.RoomId, request.Skip, request.Take, cancellationToken);

        return messages.Select(MessageDto.FromEntity);
    }
}
