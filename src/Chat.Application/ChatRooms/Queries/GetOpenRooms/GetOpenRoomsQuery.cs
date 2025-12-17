using Chat.Application.Common.Models;
using MediatR;

namespace Chat.Application.ChatRooms.Queries.GetOpenRooms;

public record GetOpenRoomsQuery(int Skip = 0, int Take = 20, string? SearchTerm = null)
    : IRequest<IEnumerable<ChatRoomDto>>;
