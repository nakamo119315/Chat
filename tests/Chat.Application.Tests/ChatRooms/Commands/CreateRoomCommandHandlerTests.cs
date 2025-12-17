using Chat.Application.ChatRooms.Commands.CreateRoom;
using Chat.Application.Common.Interfaces;
using Chat.Domain.Entities;
using Chat.Domain.Enums;
using Chat.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace Chat.Application.Tests.ChatRooms.Commands;

public class CreateRoomCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<ICurrentUserService> _currentUserServiceMock;
    private readonly Mock<IChatRoomRepository> _chatRoomRepositoryMock;
    private readonly Mock<IRoomMemberRepository> _roomMemberRepositoryMock;
    private readonly CreateRoomCommandHandler _handler;

    public CreateRoomCommandHandlerTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _currentUserServiceMock = new Mock<ICurrentUserService>();
        _chatRoomRepositoryMock = new Mock<IChatRoomRepository>();
        _roomMemberRepositoryMock = new Mock<IRoomMemberRepository>();

        _unitOfWorkMock.Setup(x => x.ChatRooms).Returns(_chatRoomRepositoryMock.Object);
        _unitOfWorkMock.Setup(x => x.RoomMembers).Returns(_roomMemberRepositoryMock.Object);

        _handler = new CreateRoomCommandHandler(_unitOfWorkMock.Object, _currentUserServiceMock.Object);
    }

    [Fact]
    public async Task Handle_WhenUserAuthenticated_ShouldCreateRoom()
    {
        // Arrange
        var userId = Guid.NewGuid();
        _currentUserServiceMock.Setup(x => x.UserId).Returns(userId);

        _chatRoomRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<ChatRoom>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ChatRoom r, CancellationToken _) => r);

        _roomMemberRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<RoomMember>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((RoomMember m, CancellationToken _) => m);

        var command = new CreateRoomCommand("Test Room", RoomType.Open, "Description");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Succeeded.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Name.Should().Be("Test Room");
        result.Data.RoomType.Should().Be(RoomType.Open);
        result.Data.Description.Should().Be("Description");

        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenUserNotAuthenticated_ShouldReturnFailure()
    {
        // Arrange
        _currentUserServiceMock.Setup(x => x.UserId).Returns((Guid?)null);

        var command = new CreateRoomCommand("Test Room", RoomType.Open);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Succeeded.Should().BeFalse();
        result.Errors.Should().Contain("User not authenticated");
    }
}
