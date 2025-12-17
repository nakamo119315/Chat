using Chat.Application.Common.Models;
using MediatR;

namespace Chat.Application.Messages.Commands.SendMessage;

public record SendMessageCommand(Guid RoomId, string Content) : IRequest<Result<MessageDto>>;
