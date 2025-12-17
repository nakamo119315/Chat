using Chat.Application.Common.Models;
using MediatR;

namespace Chat.Application.Invitations.Commands.CreateInvitation;

public record CreateInvitationCommand(
    Guid RoomId,
    Guid? InvitedUserId = null,
    int? ValidForHours = null
) : IRequest<Result<InvitationDto>>;
