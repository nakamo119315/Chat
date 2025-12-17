using Chat.Domain.Entities;
using Chat.Domain.Enums;
using FluentAssertions;

namespace Chat.Domain.Tests.Entities;

public class InvitationTests
{
    [Fact]
    public void CreateForUser_ShouldCreateDirectInvitation()
    {
        // Arrange
        var roomId = Guid.NewGuid();
        var invitedByUserId = Guid.NewGuid();
        var invitedUserId = Guid.NewGuid();

        // Act
        var invitation = Invitation.CreateForUser(roomId, invitedByUserId, invitedUserId);

        // Assert
        invitation.Should().NotBeNull();
        invitation.Id.Should().NotBeEmpty();
        invitation.ChatRoomId.Should().Be(roomId);
        invitation.InvitedByUserId.Should().Be(invitedByUserId);
        invitation.InvitedUserId.Should().Be(invitedUserId);
        invitation.InvitationToken.Should().BeNull();
        invitation.Status.Should().Be(InvitationStatus.Pending);
    }

    [Fact]
    public void CreateWithToken_ShouldCreateTokenBasedInvitation()
    {
        // Arrange
        var roomId = Guid.NewGuid();
        var invitedByUserId = Guid.NewGuid();

        // Act
        var invitation = Invitation.CreateWithToken(roomId, invitedByUserId, TimeSpan.FromHours(24));

        // Assert
        invitation.Should().NotBeNull();
        invitation.InvitationToken.Should().NotBeNullOrEmpty();
        invitation.InvitedUserId.Should().BeNull();
        invitation.ExpiresAt.Should().BeCloseTo(DateTime.UtcNow.AddHours(24), TimeSpan.FromMinutes(1));
    }

    [Fact]
    public void Accept_ShouldChangeStatusToAccepted()
    {
        // Arrange
        var invitation = Invitation.CreateForUser(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());

        // Act
        invitation.Accept();

        // Assert
        invitation.Status.Should().Be(InvitationStatus.Accepted);
        invitation.RespondedAt.Should().NotBeNull();
    }

    [Fact]
    public void Reject_ShouldChangeStatusToRejected()
    {
        // Arrange
        var invitation = Invitation.CreateForUser(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());

        // Act
        invitation.Reject();

        // Assert
        invitation.Status.Should().Be(InvitationStatus.Rejected);
        invitation.RespondedAt.Should().NotBeNull();
    }

    [Fact]
    public void Accept_WhenAlreadyResponded_ShouldThrowException()
    {
        // Arrange
        var invitation = Invitation.CreateForUser(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        invitation.Accept();

        // Act
        var act = () => invitation.Accept();

        // Assert
        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void IsValid_WhenPendingAndNotExpired_ShouldReturnTrue()
    {
        // Arrange
        var invitation = Invitation.CreateForUser(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());

        // Act & Assert
        invitation.IsValid().Should().BeTrue();
    }

    [Fact]
    public void IsValid_WhenAccepted_ShouldReturnFalse()
    {
        // Arrange
        var invitation = Invitation.CreateForUser(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        invitation.Accept();

        // Act & Assert
        invitation.IsValid().Should().BeFalse();
    }

    [Fact]
    public void Cancel_ByInviter_ShouldChangeStatusToCancelled()
    {
        // Arrange
        var inviterId = Guid.NewGuid();
        var invitation = Invitation.CreateForUser(Guid.NewGuid(), inviterId, Guid.NewGuid());

        // Act
        invitation.Cancel(inviterId);

        // Assert
        invitation.Status.Should().Be(InvitationStatus.Cancelled);
    }

    [Fact]
    public void Cancel_ByNonInviter_ShouldThrowException()
    {
        // Arrange
        var invitation = Invitation.CreateForUser(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());

        // Act
        var act = () => invitation.Cancel(Guid.NewGuid());

        // Assert
        act.Should().Throw<UnauthorizedAccessException>();
    }
}
