using Chat.Application.Common.Interfaces;
using Chat.Application.Messages.Commands.SendMessage;
using Chat.Domain.Entities;
using Chat.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace Chat.Application.Tests.Messages.Commands;

public class SendMessageCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<ICurrentUserService> _currentUserServiceMock;
    private readonly Mock<IChatNotificationService> _notificationServiceMock;
    private readonly Mock<IRoomMemberRepository> _roomMemberRepositoryMock;
    private readonly Mock<IMessageRepository> _messageRepositoryMock;
    private readonly Mock<IChatRoomRepository> _chatRoomRepositoryMock;
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly SendMessageCommandHandler _handler;

    public SendMessageCommandHandlerTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _currentUserServiceMock = new Mock<ICurrentUserService>();
        _notificationServiceMock = new Mock<IChatNotificationService>();
        _roomMemberRepositoryMock = new Mock<IRoomMemberRepository>();
        _messageRepositoryMock = new Mock<IMessageRepository>();
        _chatRoomRepositoryMock = new Mock<IChatRoomRepository>();
        _userRepositoryMock = new Mock<IUserRepository>();

        _unitOfWorkMock.Setup(x => x.RoomMembers).Returns(_roomMemberRepositoryMock.Object);
        _unitOfWorkMock.Setup(x => x.Messages).Returns(_messageRepositoryMock.Object);
        _unitOfWorkMock.Setup(x => x.ChatRooms).Returns(_chatRoomRepositoryMock.Object);
        _unitOfWorkMock.Setup(x => x.Users).Returns(_userRepositoryMock.Object);

        _handler = new SendMessageCommandHandler(
            _unitOfWorkMock.Object,
            _currentUserServiceMock.Object,
            _notificationServiceMock.Object);
    }

    [Fact]
    public async Task Handle_WhenUserIsMember_ShouldSendMessage()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        _currentUserServiceMock.Setup(x => x.UserId).Returns(userId);

        _roomMemberRepositoryMock
            .Setup(x => x.IsMemberAsync(roomId, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        _messageRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<Message>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Message m, CancellationToken _) => m);

        var user = User.Create("test@example.com", "testuser", "Test User");
        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        var command = new SendMessageCommand(roomId, "Hello World");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Succeeded.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Content.Should().Be("Hello World");

        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenUserIsNotMember_ShouldReturnFailure()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        _currentUserServiceMock.Setup(x => x.UserId).Returns(userId);

        _roomMemberRepositoryMock
            .Setup(x => x.IsMemberAsync(roomId, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var command = new SendMessageCommand(roomId, "Hello World");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Succeeded.Should().BeFalse();
        result.Errors.Should().Contain("You are not a member of this room");
    }

    [Fact]
    public async Task Handle_WhenUserNotAuthenticated_ShouldReturnFailure()
    {
        // Arrange
        _currentUserServiceMock.Setup(x => x.UserId).Returns((Guid?)null);

        var command = new SendMessageCommand(Guid.NewGuid(), "Hello World");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Succeeded.Should().BeFalse();
        result.Errors.Should().Contain("User not authenticated");
    }
}
