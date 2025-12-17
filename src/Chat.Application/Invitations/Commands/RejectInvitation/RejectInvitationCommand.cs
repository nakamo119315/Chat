using Chat.Application.Common.Models;
using MediatR;

namespace Chat.Application.Invitations.Commands.RejectInvitation;

public record RejectInvitationCommand(Guid InvitationId) : IRequest<Result>;
