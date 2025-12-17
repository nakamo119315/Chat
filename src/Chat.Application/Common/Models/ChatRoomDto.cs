using Chat.Domain.Entities;
using Chat.Domain.Enums;

namespace Chat.Application.Common.Models;

public class ChatRoomDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public RoomType RoomType { get; set; }
    public Guid CreatedByUserId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? LastActivityAt { get; set; }
    public int MemberCount { get; set; }

    public static ChatRoomDto FromEntity(ChatRoom room, int? memberCount = null)
    {
        return new ChatRoomDto
        {
            Id = room.Id,
            Name = room.Name,
            Description = room.Description,
            RoomType = room.RoomType,
            CreatedByUserId = room.CreatedByUserId,
            CreatedAt = room.CreatedAt,
            LastActivityAt = room.LastActivityAt,
            MemberCount = memberCount ?? room.Members.Count
        };
    }
}

public class ChatRoomDetailDto : ChatRoomDto
{
    public List<RoomMemberDto> Members { get; set; } = new();

    public static ChatRoomDetailDto FromEntityWithMembers(ChatRoom room)
    {
        return new ChatRoomDetailDto
        {
            Id = room.Id,
            Name = room.Name,
            Description = room.Description,
            RoomType = room.RoomType,
            CreatedByUserId = room.CreatedByUserId,
            CreatedAt = room.CreatedAt,
            LastActivityAt = room.LastActivityAt,
            MemberCount = room.Members.Count,
            Members = room.Members.Select(m => RoomMemberDto.FromEntity(m)).ToList()
        };
    }
}

public class RoomMemberDto
{
    public Guid UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string? ProfileImageUrl { get; set; }
    public MemberRole Role { get; set; }
    public DateTime JoinedAt { get; set; }
    public bool IsOnline { get; set; }

    public static RoomMemberDto FromEntity(RoomMember member)
    {
        return new RoomMemberDto
        {
            UserId = member.UserId,
            UserName = member.User?.UserName ?? string.Empty,
            DisplayName = member.User?.DisplayName ?? string.Empty,
            ProfileImageUrl = member.User?.ProfileImageUrl,
            Role = member.Role,
            JoinedAt = member.JoinedAt,
            IsOnline = member.User?.IsOnline ?? false
        };
    }
}
