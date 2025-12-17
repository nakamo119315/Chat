using Chat.Domain.Entities;
using Chat.Domain.Enums;
using Chat.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Chat.Infrastructure.Persistence.Repositories;

public class RoomMemberRepository : IRoomMemberRepository
{
    private readonly ApplicationDbContext _context;

    public RoomMemberRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<RoomMember?> GetAsync(Guid roomId, Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.RoomMembers
            .Include(m => m.User)
            .FirstOrDefaultAsync(m => m.ChatRoomId == roomId && m.UserId == userId, cancellationToken);
    }

    public async Task<IEnumerable<RoomMember>> GetRoomMembersAsync(Guid roomId, CancellationToken cancellationToken = default)
    {
        return await _context.RoomMembers
            .Include(m => m.User)
            .Where(m => m.ChatRoomId == roomId)
            .OrderBy(m => m.Role)
            .ThenBy(m => m.JoinedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<RoomMember> AddAsync(RoomMember member, CancellationToken cancellationToken = default)
    {
        await _context.RoomMembers.AddAsync(member, cancellationToken);
        return member;
    }

    public Task UpdateAsync(RoomMember member, CancellationToken cancellationToken = default)
    {
        _context.RoomMembers.Update(member);
        return Task.CompletedTask;
    }

    public async Task DeleteAsync(Guid roomId, Guid userId, CancellationToken cancellationToken = default)
    {
        var member = await _context.RoomMembers
            .FirstOrDefaultAsync(m => m.ChatRoomId == roomId && m.UserId == userId, cancellationToken);

        if (member != null)
        {
            _context.RoomMembers.Remove(member);
        }
    }

    public async Task<bool> IsMemberAsync(Guid roomId, Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.RoomMembers
            .AnyAsync(m => m.ChatRoomId == roomId && m.UserId == userId, cancellationToken);
    }

    public async Task<MemberRole?> GetRoleAsync(Guid roomId, Guid userId, CancellationToken cancellationToken = default)
    {
        var member = await _context.RoomMembers
            .FirstOrDefaultAsync(m => m.ChatRoomId == roomId && m.UserId == userId, cancellationToken);

        return member?.Role;
    }
}
