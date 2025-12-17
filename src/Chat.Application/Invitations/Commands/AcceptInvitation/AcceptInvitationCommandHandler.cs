using Chat.Application.Common.Interfaces;
using Chat.Application.Common.Models;
using Chat.Domain.Entities;
using Chat.Domain.Enums;
using Chat.Domain.Interfaces;
using MediatR;

namespace Chat.Application.Invitations.Commands.AcceptInvitation;

public class AcceptInvitationCommandHandler : IRequestHandler<AcceptInvitationCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IChatNotificationService _notificationService;

    public AcceptInvitationCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IChatNotificationService notificationService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _notificationService = notificationService;
    }

    public async Task<Result> Handle(AcceptInvitationCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.UserId.HasValue)
        {
            return Result.Failure("User not authenticated");
        }

        var userId = _currentUserService.UserId.Value;

        Invitation? invitation = null;

        if (request.InvitationId.HasValue)
        {
            invitation = await _unitOfWork.Invitations.GetByIdAsync(request.InvitationId.Value, cancellationToken);
        }
        else if (!string.IsNullOrEmpty(request.Token))
        {
            invitation = await _unitOfWork.Invitations.GetByTokenAsync(request.Token, cancellationToken);
        }

        if (invitation == null)
        {
            return Result.Failure("Invitation not found");
        }

        if (!invitation.IsValid())
        {
            return Result.Failure("Invitation is no longer valid");
        }

        if (invitation.InvitedUserId.HasValue && invitation.InvitedUserId != userId)
        {
            return Result.Failure("This invitation is for a different user");
        }

        if (await _unitOfWork.RoomMembers.IsMemberAsync(invitation.ChatRoomId, userId, cancellationToken))
        {
            return Result.Failure("Already a member of this room");
        }

        try
        {
            invitation.Accept(userId);
        }
        catch (InvalidOperationException ex)
        {
            return Result.Failure(ex.Message);
        }

        await _unitOfWork.Invitations.UpdateAsync(invitation, cancellationToken);

        var member = RoomMember.Create(invitation.ChatRoomId, userId, MemberRole.Member);
        await _unitOfWork.RoomMembers.AddAsync(member, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var user = await _unitOfWork.Users.GetByIdAsync(userId, cancellationToken);
        if (user != null)
        {
            await _notificationService.NotifyUserJoinedRoomAsync(invitation.ChatRoomId, UserDto.FromEntity(user));
        }

        return Result.Success();
    }
}
