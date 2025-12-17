using Chat.Application.Common.Interfaces;
using Chat.Application.Common.Models;
using Chat.Domain.Enums;
using Chat.Domain.Interfaces;
using MediatR;

namespace Chat.Application.ChatRooms.Commands.LeaveRoom;

public class LeaveRoomCommandHandler : IRequestHandler<LeaveRoomCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IChatNotificationService _notificationService;

    public LeaveRoomCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IChatNotificationService notificationService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _notificationService = notificationService;
    }

    public async Task<Result> Handle(LeaveRoomCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.UserId.HasValue)
        {
            return Result.Failure("User not authenticated");
        }

        var userId = _currentUserService.UserId.Value;

        var member = await _unitOfWork.RoomMembers.GetAsync(request.RoomId, userId, cancellationToken);
        if (member == null)
        {
            return Result.Failure("Not a member of this room");
        }

        if (member.Role == MemberRole.Owner)
        {
            return Result.Failure("Owner cannot leave the room. Transfer ownership or delete the room instead.");
        }

        await _unitOfWork.RoomMembers.DeleteAsync(request.RoomId, userId, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _notificationService.NotifyUserLeftRoomAsync(request.RoomId, userId);

        return Result.Success();
    }
}
