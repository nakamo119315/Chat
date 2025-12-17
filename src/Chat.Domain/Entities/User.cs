namespace Chat.Domain.Entities;

public class User : Entity<Guid>
{
    public string Email { get; private set; } = string.Empty;
    public string UserName { get; private set; } = string.Empty;
    public string DisplayName { get; private set; } = string.Empty;
    public string? ProfileImageUrl { get; private set; }
    public bool IsEmailVerified { get; private set; }
    public bool IsOnline { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? LastLoginAt { get; private set; }

    private readonly List<RoomMember> _roomMemberships = new();
    public IReadOnlyCollection<RoomMember> RoomMemberships => _roomMemberships.AsReadOnly();

    private readonly List<Message> _messages = new();
    public IReadOnlyCollection<Message> Messages => _messages.AsReadOnly();

    private User() { }

    public static User Create(string email, string userName, string displayName, string? profileImageUrl = null)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email cannot be empty", nameof(email));

        if (string.IsNullOrWhiteSpace(userName))
            throw new ArgumentException("UserName cannot be empty", nameof(userName));

        if (string.IsNullOrWhiteSpace(displayName))
            throw new ArgumentException("DisplayName cannot be empty", nameof(displayName));

        return new User
        {
            Id = Guid.NewGuid(),
            Email = email.ToLowerInvariant(),
            UserName = userName,
            DisplayName = displayName,
            ProfileImageUrl = profileImageUrl,
            IsEmailVerified = false,
            IsOnline = false,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void UpdateDisplayName(string displayName)
    {
        if (string.IsNullOrWhiteSpace(displayName))
            throw new ArgumentException("DisplayName cannot be empty", nameof(displayName));

        DisplayName = displayName;
    }

    public void UpdateProfileImage(string? imageUrl)
    {
        ProfileImageUrl = imageUrl;
    }

    public void VerifyEmail()
    {
        IsEmailVerified = true;
    }

    public void SetOnlineStatus(bool isOnline)
    {
        IsOnline = isOnline;
        if (isOnline)
        {
            LastLoginAt = DateTime.UtcNow;
        }
    }
}
