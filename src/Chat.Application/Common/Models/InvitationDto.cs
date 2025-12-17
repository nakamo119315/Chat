using Chat.Domain.Entities;
using Chat.Domain.Enums;

namespace Chat.Application.Common.Models;

public class InvitationDto
{
    public Guid Id { get; set; }
    public Guid ChatRoomId { get; set; }
    public string ChatRoomName { get; set; } = string.Empty;
    public Guid InvitedByUserId { get; set; }
    public string InvitedByUserName { get; set; } = string.Empty;
    public Guid? InvitedUserId { get; set; }
    public string? InvitedUserName { get; set; }
    public string? InvitationToken { get; set; }
    public InvitationStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }

    public static InvitationDto FromEntity(Invitation invitation)
    {
        return new InvitationDto
        {
            Id = invitation.Id,
            ChatRoomId = invitation.ChatRoomId,
            ChatRoomName = invitation.ChatRoom?.Name ?? string.Empty,
            InvitedByUserId = invitation.InvitedByUserId,
            InvitedByUserName = invitation.InvitedByUser?.DisplayName ?? string.Empty,
            InvitedUserId = invitation.InvitedUserId,
            InvitedUserName = invitation.InvitedUser?.DisplayName,
            InvitationToken = invitation.InvitationToken,
            Status = invitation.Status,
            CreatedAt = invitation.CreatedAt,
            ExpiresAt = invitation.ExpiresAt
        };
    }
}
