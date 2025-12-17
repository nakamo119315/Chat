using Chat.Application.Common.Interfaces;
using Chat.Application.Common.Models;
using Chat.Domain.Entities;
using Chat.Domain.Enums;
using Chat.Domain.Interfaces;
using MediatR;

namespace Chat.Application.ChatRooms.Commands.JoinRoom;

public class JoinRoomCommandHandler : IRequestHandler<JoinRoomCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IChatNotificationService _notificationService;

    public JoinRoomCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IChatNotificationService notificationService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _notificationService = notificationService;
    }

    public async Task<Result> Handle(JoinRoomCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.UserId.HasValue)
        {
            return Result.Failure("User not authenticated");
        }

        var userId = _currentUserService.UserId.Value;

        var room = await _unitOfWork.ChatRooms.GetByIdAsync(request.RoomId, cancellationToken);
        if (room == null)
        {
            return Result.Failure("Room not found");
        }

        if (room.RoomType != RoomType.Open)
        {
            return Result.Failure("Cannot join private room without invitation");
        }

        if (await _unitOfWork.RoomMembers.IsMemberAsync(request.RoomId, userId, cancellationToken))
        {
            return Result.Failure("Already a member of this room");
        }

        var member = RoomMember.Create(request.RoomId, userId, MemberRole.Member);
        await _unitOfWork.RoomMembers.AddAsync(member, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var user = await _unitOfWork.Users.GetByIdAsync(userId, cancellationToken);
        if (user != null)
        {
            await _notificationService.NotifyUserJoinedRoomAsync(request.RoomId, UserDto.FromEntity(user));
        }

        return Result.Success();
    }
}
