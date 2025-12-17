using Chat.Application.Common.Models;
using Chat.Domain.Enums;
using MediatR;

namespace Chat.Application.ChatRooms.Commands.CreateRoom;

public record CreateRoomCommand(
    string Name,
    RoomType RoomType,
    string? Description = null
) : IRequest<Result<ChatRoomDto>>;
