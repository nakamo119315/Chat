using Chat.Application.Common.Models;
using MediatR;

namespace Chat.Application.ChatRooms.Commands.DeleteRoom;

public record DeleteRoomCommand(Guid RoomId) : IRequest<Result>;
