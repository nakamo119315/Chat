using Chat.Application.Common.Models;

namespace Chat.Application.Common.Interfaces;

public interface IChatNotificationService
{
    Task NotifyNewMessageAsync(Guid roomId, MessageDto message);
    Task NotifyMessageEditedAsync(Guid roomId, MessageDto message);
    Task NotifyMessageDeletedAsync(Guid roomId, Guid messageId);
    Task NotifyUserJoinedRoomAsync(Guid roomId, UserDto user);
    Task NotifyUserLeftRoomAsync(Guid roomId, Guid userId);
    Task NotifyUserTypingAsync(Guid roomId, Guid userId, string userName);
    Task NotifyUserOnlineStatusChangedAsync(Guid userId, bool isOnline);
    Task NotifyInvitationReceivedAsync(Guid userId, InvitationDto invitation);
}
