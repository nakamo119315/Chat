using Chat.Domain.Entities;
using Chat.Domain.Enums;
using Chat.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Chat.Infrastructure.Persistence.Repositories;

public class ChatRoomRepository : IChatRoomRepository
{
    private readonly ApplicationDbContext _context;

    public ChatRoomRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ChatRoom?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.ChatRooms.FindAsync(new object[] { id }, cancellationToken);
    }

    public async Task<ChatRoom?> GetByIdWithMembersAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.ChatRooms
            .Include(r => r.Members)
                .ThenInclude(m => m.User)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<ChatRoom>> GetUserRoomsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.ChatRooms
            .Where(r => r.Members.Any(m => m.UserId == userId))
            .OrderByDescending(r => r.LastActivityAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<ChatRoom>> GetOpenRoomsAsync(int skip = 0, int take = 20, CancellationToken cancellationToken = default)
    {
        return await _context.ChatRooms
            .Where(r => r.RoomType == RoomType.Open)
            .OrderByDescending(r => r.LastActivityAt)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<ChatRoom>> SearchOpenRoomsAsync(string searchTerm, CancellationToken cancellationToken = default)
    {
        var term = searchTerm.ToLowerInvariant();
        return await _context.ChatRooms
            .Where(r => r.RoomType == RoomType.Open &&
                       (r.Name.ToLower().Contains(term) ||
                        (r.Description != null && r.Description.ToLower().Contains(term))))
            .OrderByDescending(r => r.LastActivityAt)
            .Take(20)
            .ToListAsync(cancellationToken);
    }

    public async Task<ChatRoom> AddAsync(ChatRoom room, CancellationToken cancellationToken = default)
    {
        await _context.ChatRooms.AddAsync(room, cancellationToken);
        return room;
    }

    public Task UpdateAsync(ChatRoom room, CancellationToken cancellationToken = default)
    {
        _context.ChatRooms.Update(room);
        return Task.CompletedTask;
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var room = await _context.ChatRooms.FindAsync(new object[] { id }, cancellationToken);
        if (room != null)
        {
            _context.ChatRooms.Remove(room);
        }
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.ChatRooms.AnyAsync(r => r.Id == id, cancellationToken);
    }

    public async Task<int> GetMemberCountAsync(Guid roomId, CancellationToken cancellationToken = default)
    {
        return await _context.RoomMembers.CountAsync(m => m.ChatRoomId == roomId, cancellationToken);
    }
}
