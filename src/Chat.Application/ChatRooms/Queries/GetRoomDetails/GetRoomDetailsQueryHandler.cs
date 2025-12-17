using Chat.Application.Common.Interfaces;
using Chat.Application.Common.Models;
using Chat.Domain.Enums;
using Chat.Domain.Interfaces;
using MediatR;

namespace Chat.Application.ChatRooms.Queries.GetRoomDetails;

public class GetRoomDetailsQueryHandler : IRequestHandler<GetRoomDetailsQuery, ChatRoomDetailDto?>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public GetRoomDetailsQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<ChatRoomDetailDto?> Handle(GetRoomDetailsQuery request, CancellationToken cancellationToken)
    {
        var room = await _unitOfWork.ChatRooms.GetByIdWithMembersAsync(request.RoomId, cancellationToken);
        if (room == null)
        {
            return null;
        }

        if (room.RoomType == RoomType.Private && _currentUserService.UserId.HasValue)
        {
            var isMember = await _unitOfWork.RoomMembers.IsMemberAsync(request.RoomId, _currentUserService.UserId.Value, cancellationToken);
            if (!isMember)
            {
                return null;
            }
        }

        return ChatRoomDetailDto.FromEntityWithMembers(room);
    }
}
