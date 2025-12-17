using Chat.Domain.Entities;

namespace Chat.Application.Common.Models;

public class UserDto
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string? ProfileImageUrl { get; set; }
    public bool IsOnline { get; set; }
    public DateTime CreatedAt { get; set; }

    public static UserDto FromEntity(User user)
    {
        return new UserDto
        {
            Id = user.Id,
            Email = user.Email,
            UserName = user.UserName,
            DisplayName = user.DisplayName,
            ProfileImageUrl = user.ProfileImageUrl,
            IsOnline = user.IsOnline,
            CreatedAt = user.CreatedAt
        };
    }
}
