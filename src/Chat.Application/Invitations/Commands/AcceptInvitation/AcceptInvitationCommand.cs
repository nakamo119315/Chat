using Chat.Application.Common.Models;
using MediatR;

namespace Chat.Application.Invitations.Commands.AcceptInvitation;

public record AcceptInvitationCommand(Guid? InvitationId = null, string? Token = null) : IRequest<Result>;
