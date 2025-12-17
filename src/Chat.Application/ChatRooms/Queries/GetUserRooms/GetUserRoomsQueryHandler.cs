using Chat.Application.Common.Interfaces;
using Chat.Application.Common.Models;
using Chat.Domain.Interfaces;
using MediatR;

namespace Chat.Application.ChatRooms.Queries.GetUserRooms;

public class GetUserRoomsQueryHandler : IRequestHandler<GetUserRoomsQuery, IEnumerable<ChatRoomDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public GetUserRoomsQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<IEnumerable<ChatRoomDto>> Handle(GetUserRoomsQuery request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.UserId.HasValue)
        {
            return Enumerable.Empty<ChatRoomDto>();
        }

        var rooms = await _unitOfWork.ChatRooms.GetUserRoomsAsync(_currentUserService.UserId.Value, cancellationToken);

        var roomDtos = new List<ChatRoomDto>();
        foreach (var room in rooms)
        {
            var memberCount = await _unitOfWork.ChatRooms.GetMemberCountAsync(room.Id, cancellationToken);
            roomDtos.Add(ChatRoomDto.FromEntity(room, memberCount));
        }

        return roomDtos;
    }
}
