using Chat.Application.Common.Models;
using MediatR;

namespace Chat.Application.Messages.Queries.GetRoomMessages;

public record GetRoomMessagesQuery(Guid RoomId, int Skip = 0, int Take = 50) : IRequest<IEnumerable<MessageDto>>;
