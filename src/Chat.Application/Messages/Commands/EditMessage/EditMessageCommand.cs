using Chat.Application.Common.Models;
using MediatR;

namespace Chat.Application.Messages.Commands.EditMessage;

public record EditMessageCommand(Guid MessageId, string NewContent) : IRequest<Result<MessageDto>>;
