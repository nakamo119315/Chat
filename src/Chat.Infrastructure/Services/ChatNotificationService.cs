using Chat.Application.Common.Interfaces;
using Chat.Application.Common.Models;
using Chat.Infrastructure.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace Chat.Infrastructure.Services;

public class ChatNotificationService : IChatNotificationService
{
    private readonly IHubContext<ChatHub> _hubContext;

    public ChatNotificationService(IHubContext<ChatHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public async Task NotifyNewMessageAsync(Guid roomId, MessageDto message)
    {
        await _hubContext.Clients.Group(roomId.ToString())
            .SendAsync("ReceiveMessage", message);
    }

    public async Task NotifyMessageEditedAsync(Guid roomId, MessageDto message)
    {
        await _hubContext.Clients.Group(roomId.ToString())
            .SendAsync("MessageEdited", message);
    }

    public async Task NotifyMessageDeletedAsync(Guid roomId, Guid messageId)
    {
        await _hubContext.Clients.Group(roomId.ToString())
            .SendAsync("MessageDeleted", roomId, messageId);
    }

    public async Task NotifyUserJoinedRoomAsync(Guid roomId, UserDto user)
    {
        await _hubContext.Clients.Group(roomId.ToString())
            .SendAsync("UserJoinedRoom", roomId, user);
    }

    public async Task NotifyUserLeftRoomAsync(Guid roomId, Guid userId)
    {
        await _hubContext.Clients.Group(roomId.ToString())
            .SendAsync("UserLeftRoom", roomId, userId);
    }

    public async Task NotifyUserTypingAsync(Guid roomId, Guid userId, string userName)
    {
        await _hubContext.Clients.Group(roomId.ToString())
            .SendAsync("UserTyping", roomId, userId, userName);
    }

    public async Task NotifyUserOnlineStatusChangedAsync(Guid userId, bool isOnline)
    {
        await _hubContext.Clients.All
            .SendAsync("UserOnlineStatusChanged", userId, isOnline);
    }

    public async Task NotifyInvitationReceivedAsync(Guid userId, InvitationDto invitation)
    {
        await _hubContext.Clients.User(userId.ToString())
            .SendAsync("InvitationReceived", invitation);
    }
}
