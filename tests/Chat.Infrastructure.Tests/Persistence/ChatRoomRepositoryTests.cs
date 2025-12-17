using Chat.Domain.Entities;
using Chat.Domain.Enums;
using Chat.Infrastructure.Persistence;
using Chat.Infrastructure.Persistence.Repositories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace Chat.Infrastructure.Tests.Persistence;

public class ChatRoomRepositoryTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly ChatRoomRepository _repository;

    public ChatRoomRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        _repository = new ChatRoomRepository(_context);
    }

    public void Dispose()
    {
        _context.Dispose();
    }

    [Fact]
    public async Task AddAsync_ShouldAddRoom()
    {
        // Arrange
        var room = ChatRoom.Create("Test Room", RoomType.Open, Guid.NewGuid(), "Description");

        // Act
        var result = await _repository.AddAsync(room);
        await _context.SaveChangesAsync();

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(room.Id);

        var savedRoom = await _context.ChatRooms.FindAsync(room.Id);
        savedRoom.Should().NotBeNull();
    }

    [Fact]
    public async Task GetByIdAsync_WhenRoomExists_ShouldReturnRoom()
    {
        // Arrange
        var room = ChatRoom.Create("Test Room", RoomType.Open, Guid.NewGuid());
        await _context.ChatRooms.AddAsync(room);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByIdAsync(room.Id);

        // Assert
        result.Should().NotBeNull();
        result!.Name.Should().Be("Test Room");
    }

    [Fact]
    public async Task GetByIdAsync_WhenRoomDoesNotExist_ShouldReturnNull()
    {
        // Act
        var result = await _repository.GetByIdAsync(Guid.NewGuid());

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetOpenRoomsAsync_ShouldReturnOnlyOpenRooms()
    {
        // Arrange
        var openRoom1 = ChatRoom.Create("Open Room 1", RoomType.Open, Guid.NewGuid());
        var openRoom2 = ChatRoom.Create("Open Room 2", RoomType.Open, Guid.NewGuid());
        var privateRoom = ChatRoom.Create("Private Room", RoomType.Private, Guid.NewGuid());

        await _context.ChatRooms.AddRangeAsync(openRoom1, openRoom2, privateRoom);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetOpenRoomsAsync();

        // Assert
        result.Should().HaveCount(2);
        result.Should().AllSatisfy(r => r.RoomType.Should().Be(RoomType.Open));
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateRoom()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var room = ChatRoom.Create("Test Room", RoomType.Open, userId);
        var member = RoomMember.Create(room.Id, userId, MemberRole.Owner);
        room.AddMember(member);
        await _context.ChatRooms.AddAsync(room);
        await _context.SaveChangesAsync();
        _context.Entry(room).State = EntityState.Detached;

        // Reload the room to get a fresh instance
        var roomToUpdate = await _context.ChatRooms
            .Include(r => r.Members)
            .FirstAsync(r => r.Id == room.Id);

        // Act
        roomToUpdate.UpdateName("Updated Room", userId);
        await _repository.UpdateAsync(roomToUpdate);
        await _context.SaveChangesAsync();

        // Assert
        var updatedRoom = await _context.ChatRooms.FindAsync(room.Id);
        updatedRoom!.Name.Should().Be("Updated Room");
    }

    [Fact]
    public async Task DeleteAsync_ShouldRemoveRoom()
    {
        // Arrange
        var room = ChatRoom.Create("Test Room", RoomType.Open, Guid.NewGuid());
        await _context.ChatRooms.AddAsync(room);
        await _context.SaveChangesAsync();

        // Act
        await _repository.DeleteAsync(room.Id);
        await _context.SaveChangesAsync();

        // Assert
        var deletedRoom = await _context.ChatRooms.FindAsync(room.Id);
        deletedRoom.Should().BeNull();
    }

    [Fact]
    public async Task ExistsAsync_WhenRoomExists_ShouldReturnTrue()
    {
        // Arrange
        var room = ChatRoom.Create("Test Room", RoomType.Open, Guid.NewGuid());
        await _context.ChatRooms.AddAsync(room);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.ExistsAsync(room.Id);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public async Task ExistsAsync_WhenRoomDoesNotExist_ShouldReturnFalse()
    {
        // Act
        var result = await _repository.ExistsAsync(Guid.NewGuid());

        // Assert
        result.Should().BeFalse();
    }
}
