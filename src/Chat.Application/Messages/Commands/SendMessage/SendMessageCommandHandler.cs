using Chat.Application.Common.Interfaces;
using Chat.Application.Common.Models;
using Chat.Domain.Entities;
using Chat.Domain.Interfaces;
using MediatR;

namespace Chat.Application.Messages.Commands.SendMessage;

public class SendMessageCommandHandler : IRequestHandler<SendMessageCommand, Result<MessageDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IChatNotificationService _notificationService;

    public SendMessageCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IChatNotificationService notificationService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _notificationService = notificationService;
    }

    public async Task<Result<MessageDto>> Handle(SendMessageCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.UserId.HasValue)
        {
            return Result<MessageDto>.Failure("User not authenticated");
        }

        var userId = _currentUserService.UserId.Value;

        if (!await _unitOfWork.RoomMembers.IsMemberAsync(request.RoomId, userId, cancellationToken))
        {
            return Result<MessageDto>.Failure("You are not a member of this room");
        }

        var message = Message.Create(request.RoomId, userId, request.Content);
        await _unitOfWork.Messages.AddAsync(message, cancellationToken);

        var room = await _unitOfWork.ChatRooms.GetByIdAsync(request.RoomId, cancellationToken);
        room?.UpdateLastActivity();
        if (room != null)
        {
            await _unitOfWork.ChatRooms.UpdateAsync(room, cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var user = await _unitOfWork.Users.GetByIdAsync(userId, cancellationToken);
        var messageDto = new MessageDto
        {
            Id = message.Id,
            ChatRoomId = message.ChatRoomId,
            SenderId = message.SenderId,
            SenderName = user?.DisplayName ?? string.Empty,
            SenderProfileImageUrl = user?.ProfileImageUrl,
            Content = message.Content,
            CreatedAt = message.CreatedAt,
            EditedAt = message.EditedAt,
            IsDeleted = message.IsDeleted
        };

        await _notificationService.NotifyNewMessageAsync(request.RoomId, messageDto);

        return Result<MessageDto>.Success(messageDto);
    }
}
