using Chat.Application.Common.Interfaces;
using Chat.Application.Common.Models;
using Chat.Domain.Interfaces;
using MediatR;

namespace Chat.Application.Messages.Commands.EditMessage;

public class EditMessageCommandHandler : IRequestHandler<EditMessageCommand, Result<MessageDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IChatNotificationService _notificationService;

    public EditMessageCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IChatNotificationService notificationService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _notificationService = notificationService;
    }

    public async Task<Result<MessageDto>> Handle(EditMessageCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.UserId.HasValue)
        {
            return Result<MessageDto>.Failure("User not authenticated");
        }

        var userId = _currentUserService.UserId.Value;

        var message = await _unitOfWork.Messages.GetByIdAsync(request.MessageId, cancellationToken);
        if (message == null)
        {
            return Result<MessageDto>.Failure("Message not found");
        }

        try
        {
            message.Edit(request.NewContent, userId);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Result<MessageDto>.Failure(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Result<MessageDto>.Failure(ex.Message);
        }

        await _unitOfWork.Messages.UpdateAsync(message, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var messageDto = MessageDto.FromEntity(message);
        await _notificationService.NotifyMessageEditedAsync(message.ChatRoomId, messageDto);

        return Result<MessageDto>.Success(messageDto);
    }
}
