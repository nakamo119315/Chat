using Chat.Application.Common.Models;
using MediatR;

namespace Chat.Application.ChatRooms.Queries.GetRoomDetails;

public record GetRoomDetailsQuery(Guid RoomId) : IRequest<ChatRoomDetailDto?>;
