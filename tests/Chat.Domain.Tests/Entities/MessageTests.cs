using Chat.Domain.Entities;
using FluentAssertions;

namespace Chat.Domain.Tests.Entities;

public class MessageTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateMessage()
    {
        // Arrange
        var roomId = Guid.NewGuid();
        var senderId = Guid.NewGuid();

        // Act
        var message = Message.Create(roomId, senderId, "Hello World");

        // Assert
        message.Should().NotBeNull();
        message.Id.Should().NotBeEmpty();
        message.ChatRoomId.Should().Be(roomId);
        message.SenderId.Should().Be(senderId);
        message.Content.Should().Be("Hello World");
        message.IsDeleted.Should().BeFalse();
        message.EditedAt.Should().BeNull();
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Create_WithInvalidContent_ShouldThrowException(string? content)
    {
        // Act
        var act = () => Message.Create(Guid.NewGuid(), Guid.NewGuid(), content!);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*content*");
    }

    [Fact]
    public void Delete_BySender_ShouldMarkAsDeleted()
    {
        // Arrange
        var senderId = Guid.NewGuid();
        var message = Message.Create(Guid.NewGuid(), senderId, "Hello World");

        // Act
        message.Delete(senderId);

        // Assert
        message.IsDeleted.Should().BeTrue();
        message.Content.Should().BeEmpty();
    }

    [Fact]
    public void Delete_ByNonSender_ShouldThrowException()
    {
        // Arrange
        var senderId = Guid.NewGuid();
        var message = Message.Create(Guid.NewGuid(), senderId, "Hello World");

        // Act
        var act = () => message.Delete(Guid.NewGuid());

        // Assert
        act.Should().Throw<UnauthorizedAccessException>();
    }
}
