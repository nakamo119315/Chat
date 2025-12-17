using Chat.Domain.Entities;
using FluentAssertions;

namespace Chat.Domain.Tests.Entities;

public class UserTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateUser()
    {
        // Act
        var user = User.Create("test@example.com", "testuser", "Test User");

        // Assert
        user.Should().NotBeNull();
        user.Id.Should().NotBeEmpty();
        user.Email.Should().Be("test@example.com");
        user.UserName.Should().Be("testuser");
        user.DisplayName.Should().Be("Test User");
        user.IsEmailVerified.Should().BeFalse();
        user.IsOnline.Should().BeFalse();
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Create_WithInvalidEmail_ShouldThrowException(string? email)
    {
        // Act
        var act = () => User.Create(email!, "testuser", "Test User");

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Email*");
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Create_WithInvalidUserName_ShouldThrowException(string? userName)
    {
        // Act
        var act = () => User.Create("test@example.com", userName!, "Test User");

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*UserName*");
    }

    [Fact]
    public void UpdateDisplayName_WithValidName_ShouldUpdateName()
    {
        // Arrange
        var user = User.Create("test@example.com", "testuser", "Old Name");

        // Act
        user.UpdateDisplayName("New Name");

        // Assert
        user.DisplayName.Should().Be("New Name");
    }

    [Fact]
    public void VerifyEmail_ShouldSetIsEmailVerifiedToTrue()
    {
        // Arrange
        var user = User.Create("test@example.com", "testuser", "Test User");

        // Act
        user.VerifyEmail();

        // Assert
        user.IsEmailVerified.Should().BeTrue();
    }

    [Fact]
    public void SetOnlineStatus_ToTrue_ShouldSetOnlineAndUpdateLastLogin()
    {
        // Arrange
        var user = User.Create("test@example.com", "testuser", "Test User");

        // Act
        user.SetOnlineStatus(true);

        // Assert
        user.IsOnline.Should().BeTrue();
        user.LastLoginAt.Should().NotBeNull();
    }

    [Fact]
    public void SetOnlineStatus_ToFalse_ShouldSetOffline()
    {
        // Arrange
        var user = User.Create("test@example.com", "testuser", "Test User");
        user.SetOnlineStatus(true);

        // Act
        user.SetOnlineStatus(false);

        // Assert
        user.IsOnline.Should().BeFalse();
    }
}
