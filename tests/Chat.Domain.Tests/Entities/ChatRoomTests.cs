using Chat.Domain.Entities;
using Chat.Domain.Enums;
using FluentAssertions;

namespace Chat.Domain.Tests.Entities;

public class ChatRoomTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateRoom()
    {
        // Arrange
        var userId = Guid.NewGuid();

        // Act
        var room = ChatRoom.Create("Test Room", RoomType.Open, userId, "Description");

        // Assert
        room.Should().NotBeNull();
        room.Id.Should().NotBeEmpty();
        room.Name.Should().Be("Test Room");
        room.Description.Should().Be("Description");
        room.RoomType.Should().Be(RoomType.Open);
        room.CreatedByUserId.Should().Be(userId);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Create_WithInvalidName_ShouldThrowException(string? name)
    {
        // Act
        var act = () => ChatRoom.Create(name!, RoomType.Open, Guid.NewGuid());

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Room name*");
    }

    [Fact]
    public void AddMember_ShouldAddMemberToRoom()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var room = ChatRoom.Create("Test Room", RoomType.Open, userId);
        var member = RoomMember.Create(room.Id, userId, MemberRole.Owner);

        // Act
        room.AddMember(member);

        // Assert
        room.Members.Should().HaveCount(1);
        room.IsMember(userId).Should().BeTrue();
    }

    [Fact]
    public void AddMember_WhenAlreadyMember_ShouldThrowException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var room = ChatRoom.Create("Test Room", RoomType.Open, userId);
        var member = RoomMember.Create(room.Id, userId, MemberRole.Owner);
        room.AddMember(member);

        var duplicateMember = RoomMember.Create(room.Id, userId, MemberRole.Member);

        // Act
        var act = () => room.AddMember(duplicateMember);

        // Assert
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*already a member*");
    }

    [Fact]
    public void GetMemberRole_WhenMember_ShouldReturnRole()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var room = ChatRoom.Create("Test Room", RoomType.Open, userId);
        var member = RoomMember.Create(room.Id, userId, MemberRole.Owner);
        room.AddMember(member);

        // Act
        var role = room.GetMemberRole(userId);

        // Assert
        role.Should().Be(MemberRole.Owner);
    }

    [Fact]
    public void GetMemberRole_WhenNotMember_ShouldReturnNull()
    {
        // Arrange
        var room = ChatRoom.Create("Test Room", RoomType.Open, Guid.NewGuid());

        // Act
        var role = room.GetMemberRole(Guid.NewGuid());

        // Assert
        role.Should().BeNull();
    }
}
