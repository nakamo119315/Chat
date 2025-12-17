using Chat.Application.Common.Models;
using MediatR;

namespace Chat.Application.Messages.Commands.DeleteMessage;

public record DeleteMessageCommand(Guid MessageId) : IRequest<Result>;
