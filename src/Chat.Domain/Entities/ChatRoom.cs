using Chat.Domain.Enums;

namespace Chat.Domain.Entities;

public class ChatRoom : Entity<Guid>
{
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public RoomType RoomType { get; private set; }
    public Guid CreatedByUserId { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? LastActivityAt { get; private set; }

    private readonly List<RoomMember> _members = new();
    public IReadOnlyCollection<RoomMember> Members => _members.AsReadOnly();

    private readonly List<Message> _messages = new();
    public IReadOnlyCollection<Message> Messages => _messages.AsReadOnly();

    private readonly List<Invitation> _invitations = new();
    public IReadOnlyCollection<Invitation> Invitations => _invitations.AsReadOnly();

    private ChatRoom() { }

    public static ChatRoom Create(string name, RoomType roomType, Guid createdByUserId, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Room name cannot be empty", nameof(name));

        var room = new ChatRoom
        {
            Id = Guid.NewGuid(),
            Name = name,
            Description = description,
            RoomType = roomType,
            CreatedByUserId = createdByUserId,
            CreatedAt = DateTime.UtcNow,
            LastActivityAt = DateTime.UtcNow
        };

        return room;
    }

    public void UpdateName(string name, Guid requestingUserId)
    {
        EnsureIsOwner(requestingUserId);

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Room name cannot be empty", nameof(name));

        Name = name;
    }

    public void UpdateDescription(string? description, Guid requestingUserId)
    {
        EnsureIsOwner(requestingUserId);
        Description = description;
    }

    public void AddMember(RoomMember member)
    {
        if (_members.Any(m => m.UserId == member.UserId))
            throw new InvalidOperationException("User is already a member of this room");

        _members.Add(member);
        UpdateLastActivity();
    }

    public void RemoveMember(Guid userId, Guid requestingUserId)
    {
        var member = _members.FirstOrDefault(m => m.UserId == userId);
        if (member == null)
            throw new InvalidOperationException("User is not a member of this room");

        if (userId != requestingUserId)
        {
            EnsureIsOwnerOrModerator(requestingUserId);
        }

        if (member.Role == MemberRole.Owner)
            throw new InvalidOperationException("Cannot remove the owner from the room");

        _members.Remove(member);
    }

    public void UpdateLastActivity()
    {
        LastActivityAt = DateTime.UtcNow;
    }

    public bool IsMember(Guid userId)
    {
        return _members.Any(m => m.UserId == userId);
    }

    public MemberRole? GetMemberRole(Guid userId)
    {
        return _members.FirstOrDefault(m => m.UserId == userId)?.Role;
    }

    private void EnsureIsOwner(Guid userId)
    {
        var member = _members.FirstOrDefault(m => m.UserId == userId);
        if (member?.Role != MemberRole.Owner)
            throw new UnauthorizedAccessException("Only the owner can perform this action");
    }

    private void EnsureIsOwnerOrModerator(Guid userId)
    {
        var member = _members.FirstOrDefault(m => m.UserId == userId);
        if (member?.Role != MemberRole.Owner && member?.Role != MemberRole.Moderator)
            throw new UnauthorizedAccessException("Only the owner or moderator can perform this action");
    }
}
