using Chat.Domain.Enums;

namespace Chat.Domain.Entities;

public class RoomMember : Entity<Guid>
{
    public Guid ChatRoomId { get; private set; }
    public Guid UserId { get; private set; }
    public MemberRole Role { get; private set; }
    public DateTime JoinedAt { get; private set; }

    public ChatRoom? ChatRoom { get; private set; }
    public User? User { get; private set; }

    private RoomMember() { }

    public static RoomMember Create(Guid chatRoomId, Guid userId, MemberRole role)
    {
        return new RoomMember
        {
            Id = Guid.NewGuid(),
            ChatRoomId = chatRoomId,
            UserId = userId,
            Role = role,
            JoinedAt = DateTime.UtcNow
        };
    }

    public void UpdateRole(MemberRole newRole)
    {
        if (Role == MemberRole.Owner)
            throw new InvalidOperationException("Cannot change the owner's role");

        Role = newRole;
    }
}
