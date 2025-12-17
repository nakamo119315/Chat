using Chat.Application.Common.Models;
using MediatR;

namespace Chat.Application.ChatRooms.Queries.GetUserRooms;

public record GetUserRoomsQuery : IRequest<IEnumerable<ChatRoomDto>>;
