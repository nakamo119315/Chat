using Chat.Application.Common.Models;
using MediatR;

namespace Chat.Application.ChatRooms.Commands.UpdateRoom;

public record UpdateRoomCommand(
    Guid RoomId,
    string Name,
    string? Description
) : IRequest<Result<ChatRoomDto>>;
