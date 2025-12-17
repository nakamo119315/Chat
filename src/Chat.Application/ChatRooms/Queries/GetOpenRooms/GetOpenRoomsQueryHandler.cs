using Chat.Application.Common.Models;
using Chat.Domain.Interfaces;
using MediatR;

namespace Chat.Application.ChatRooms.Queries.GetOpenRooms;

public class GetOpenRoomsQueryHandler : IRequestHandler<GetOpenRoomsQuery, IEnumerable<ChatRoomDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetOpenRoomsQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<ChatRoomDto>> Handle(GetOpenRoomsQuery request, CancellationToken cancellationToken)
    {
        var rooms = string.IsNullOrWhiteSpace(request.SearchTerm)
            ? await _unitOfWork.ChatRooms.GetOpenRoomsAsync(request.Skip, request.Take, cancellationToken)
            : await _unitOfWork.ChatRooms.SearchOpenRoomsAsync(request.SearchTerm, cancellationToken);

        var roomDtos = new List<ChatRoomDto>();
        foreach (var room in rooms)
        {
            var memberCount = await _unitOfWork.ChatRooms.GetMemberCountAsync(room.Id, cancellationToken);
            roomDtos.Add(ChatRoomDto.FromEntity(room, memberCount));
        }

        return roomDtos;
    }
}
