using Chat.Application.Common.Interfaces;
using Chat.Application.Common.Models;
using Chat.Domain.Entities;
using Chat.Domain.Enums;
using Chat.Domain.Interfaces;
using MediatR;

namespace Chat.Application.Invitations.Commands.CreateInvitation;

public class CreateInvitationCommandHandler : IRequestHandler<CreateInvitationCommand, Result<InvitationDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IChatNotificationService _notificationService;

    public CreateInvitationCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IChatNotificationService notificationService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _notificationService = notificationService;
    }

    public async Task<Result<InvitationDto>> Handle(CreateInvitationCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.UserId.HasValue)
        {
            return Result<InvitationDto>.Failure("User not authenticated");
        }

        var userId = _currentUserService.UserId.Value;

        var room = await _unitOfWork.ChatRooms.GetByIdAsync(request.RoomId, cancellationToken);
        if (room == null)
        {
            return Result<InvitationDto>.Failure("Room not found");
        }

        if (room.RoomType != RoomType.Private)
        {
            return Result<InvitationDto>.Failure("Invitations are only for private rooms");
        }

        var role = await _unitOfWork.RoomMembers.GetRoleAsync(request.RoomId, userId, cancellationToken);
        if (role != MemberRole.Owner && role != MemberRole.Moderator)
        {
            return Result<InvitationDto>.Failure("Only room owner or moderator can create invitations");
        }

        Invitation invitation;

        if (request.InvitedUserId.HasValue)
        {
            if (await _unitOfWork.RoomMembers.IsMemberAsync(request.RoomId, request.InvitedUserId.Value, cancellationToken))
            {
                return Result<InvitationDto>.Failure("User is already a member of this room");
            }

            if (await _unitOfWork.Invitations.HasPendingInvitationAsync(request.RoomId, request.InvitedUserId.Value, cancellationToken))
            {
                return Result<InvitationDto>.Failure("User already has a pending invitation");
            }

            invitation = Invitation.CreateForUser(request.RoomId, userId, request.InvitedUserId.Value);
        }
        else
        {
            var validFor = request.ValidForHours.HasValue
                ? TimeSpan.FromHours(request.ValidForHours.Value)
                : (TimeSpan?)null;

            invitation = Invitation.CreateWithToken(request.RoomId, userId, validFor);
        }

        await _unitOfWork.Invitations.AddAsync(invitation, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var invitationDto = InvitationDto.FromEntity(invitation);

        if (request.InvitedUserId.HasValue)
        {
            await _notificationService.NotifyInvitationReceivedAsync(request.InvitedUserId.Value, invitationDto);
        }

        return Result<InvitationDto>.Success(invitationDto);
    }
}
