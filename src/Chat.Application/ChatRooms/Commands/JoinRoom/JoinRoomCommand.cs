using Chat.Application.Common.Models;
using MediatR;

namespace Chat.Application.ChatRooms.Commands.JoinRoom;

public record JoinRoomCommand(Guid RoomId) : IRequest<Result>;
