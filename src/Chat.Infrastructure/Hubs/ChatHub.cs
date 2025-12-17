using System.Security.Claims;
using Chat.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Chat.Infrastructure.Hubs;

[Authorize]
public class ChatHub : Hub
{
    private readonly IUnitOfWork _unitOfWork;

    public ChatHub(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public override async Task OnConnectedAsync()
    {
        var userId = GetUserId();
        if (userId.HasValue)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId.Value);
            if (user != null)
            {
                user.SetOnlineStatus(true);
                await _unitOfWork.Users.UpdateAsync(user);
                await _unitOfWork.SaveChangesAsync();

                var rooms = await _unitOfWork.ChatRooms.GetUserRoomsAsync(userId.Value);
                foreach (var room in rooms)
                {
                    await Groups.AddToGroupAsync(Context.ConnectionId, room.Id.ToString());
                }

                await Clients.All.SendAsync("UserOnlineStatusChanged", userId.Value, true);
            }
        }

        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var userId = GetUserId();
        if (userId.HasValue)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId.Value);
            if (user != null)
            {
                user.SetOnlineStatus(false);
                await _unitOfWork.Users.UpdateAsync(user);
                await _unitOfWork.SaveChangesAsync();

                await Clients.All.SendAsync("UserOnlineStatusChanged", userId.Value, false);
            }
        }

        await base.OnDisconnectedAsync(exception);
    }

    public async Task JoinRoom(Guid roomId)
    {
        var userId = GetUserId();
        if (!userId.HasValue) return;

        var isMember = await _unitOfWork.RoomMembers.IsMemberAsync(roomId, userId.Value);
        if (isMember)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, roomId.ToString());
        }
    }

    public async Task LeaveRoom(Guid roomId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, roomId.ToString());
    }

    public async Task SendTypingIndicator(Guid roomId)
    {
        var userId = GetUserId();
        if (!userId.HasValue) return;

        var user = await _unitOfWork.Users.GetByIdAsync(userId.Value);
        if (user != null)
        {
            await Clients.OthersInGroup(roomId.ToString())
                .SendAsync("UserTyping", roomId, userId.Value, user.DisplayName);
        }
    }

    private Guid? GetUserId()
    {
        var userIdClaim = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.TryParse(userIdClaim, out var userId) ? userId : null;
    }
}
