using Chat.Application.Common.Models;
using Chat.Domain.Enums;
using MediatR;

namespace Chat.Application.Invitations.Queries.GetUserInvitations;

public record GetUserInvitationsQuery(InvitationStatus? Status = null) : IRequest<IEnumerable<InvitationDto>>;
