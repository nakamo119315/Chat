using Chat.Domain.Enums;

namespace Chat.Domain.Entities;

public class Invitation : Entity<Guid>
{
    public Guid ChatRoomId { get; private set; }
    public Guid InvitedByUserId { get; private set; }
    public Guid? InvitedUserId { get; private set; }
    public string? InvitationToken { get; private set; }
    public InvitationStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? ExpiresAt { get; private set; }
    public DateTime? RespondedAt { get; private set; }

    public ChatRoom? ChatRoom { get; private set; }
    public User? InvitedByUser { get; private set; }
    public User? InvitedUser { get; private set; }

    private Invitation() { }

    public static Invitation CreateForUser(Guid chatRoomId, Guid invitedByUserId, Guid invitedUserId)
    {
        return new Invitation
        {
            Id = Guid.NewGuid(),
            ChatRoomId = chatRoomId,
            InvitedByUserId = invitedByUserId,
            InvitedUserId = invitedUserId,
            InvitationToken = null,
            Status = InvitationStatus.Pending,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = null
        };
    }

    public static Invitation CreateWithToken(Guid chatRoomId, Guid invitedByUserId, TimeSpan? validFor = null)
    {
        var expiresAt = validFor.HasValue ? DateTime.UtcNow.Add(validFor.Value) : (DateTime?)null;

        return new Invitation
        {
            Id = Guid.NewGuid(),
            ChatRoomId = chatRoomId,
            InvitedByUserId = invitedByUserId,
            InvitedUserId = null,
            InvitationToken = GenerateToken(),
            Status = InvitationStatus.Pending,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = expiresAt
        };
    }

    public void Accept(Guid? userId = null)
    {
        EnsureCanRespond();

        if (InvitedUserId.HasValue && userId.HasValue && InvitedUserId != userId)
            throw new InvalidOperationException("This invitation is for a different user");

        Status = InvitationStatus.Accepted;
        RespondedAt = DateTime.UtcNow;

        if (!InvitedUserId.HasValue && userId.HasValue)
        {
            InvitedUserId = userId;
        }
    }

    public void Reject()
    {
        EnsureCanRespond();
        Status = InvitationStatus.Rejected;
        RespondedAt = DateTime.UtcNow;
    }

    public void Cancel(Guid requestingUserId)
    {
        if (InvitedByUserId != requestingUserId)
            throw new UnauthorizedAccessException("Only the inviter can cancel this invitation");

        if (Status != InvitationStatus.Pending)
            throw new InvalidOperationException("Only pending invitations can be cancelled");

        Status = InvitationStatus.Cancelled;
    }

    public bool IsExpired()
    {
        return ExpiresAt.HasValue && DateTime.UtcNow > ExpiresAt.Value;
    }

    public bool IsValid()
    {
        return Status == InvitationStatus.Pending && !IsExpired();
    }

    private void EnsureCanRespond()
    {
        if (Status != InvitationStatus.Pending)
            throw new InvalidOperationException("This invitation has already been responded to");

        if (IsExpired())
            throw new InvalidOperationException("This invitation has expired");
    }

    private static string GenerateToken()
    {
        return Convert.ToBase64String(Guid.NewGuid().ToByteArray())
            .Replace("/", "_")
            .Replace("+", "-")
            .TrimEnd('=');
    }
}
