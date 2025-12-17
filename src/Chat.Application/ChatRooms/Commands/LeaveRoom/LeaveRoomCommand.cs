using Chat.Application.Common.Models;
using MediatR;

namespace Chat.Application.ChatRooms.Commands.LeaveRoom;

public record LeaveRoomCommand(Guid RoomId) : IRequest<Result>;
