namespace Chat.Domain.Entities;

public class Message : Entity<Guid>
{
    public Guid ChatRoomId { get; private set; }
    public Guid SenderId { get; private set; }
    public string Content { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }
    public DateTime? EditedAt { get; private set; }
    public bool IsDeleted { get; private set; }

    public ChatRoom? ChatRoom { get; private set; }
    public User? Sender { get; private set; }

    private static readonly TimeSpan EditWindow = TimeSpan.FromMinutes(15);

    private Message() { }

    public static Message Create(Guid chatRoomId, Guid senderId, string content)
    {
        if (string.IsNullOrWhiteSpace(content))
            throw new ArgumentException("Message content cannot be empty", nameof(content));

        return new Message
        {
            Id = Guid.NewGuid(),
            ChatRoomId = chatRoomId,
            SenderId = senderId,
            Content = content,
            CreatedAt = DateTime.UtcNow,
            IsDeleted = false
        };
    }

    public void Edit(string newContent, Guid requestingUserId)
    {
        EnsureIsSender(requestingUserId);
        EnsureWithinEditWindow();

        if (string.IsNullOrWhiteSpace(newContent))
            throw new ArgumentException("Message content cannot be empty", nameof(newContent));

        Content = newContent;
        EditedAt = DateTime.UtcNow;
    }

    public void Delete(Guid requestingUserId)
    {
        EnsureIsSender(requestingUserId);
        IsDeleted = true;
        Content = string.Empty;
    }

    private void EnsureIsSender(Guid userId)
    {
        if (SenderId != userId)
            throw new UnauthorizedAccessException("Only the sender can modify this message");
    }

    private void EnsureWithinEditWindow()
    {
        if (DateTime.UtcNow - CreatedAt > EditWindow)
            throw new InvalidOperationException("Message can no longer be edited");
    }
}
