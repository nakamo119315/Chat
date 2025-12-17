using Chat.Domain.Entities;
using Chat.Domain.Enums;
using Chat.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Chat.Infrastructure.Persistence.Repositories;

public class InvitationRepository : IInvitationRepository
{
    private readonly ApplicationDbContext _context;

    public InvitationRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Invitation?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Invitations
            .Include(i => i.ChatRoom)
            .Include(i => i.InvitedByUser)
            .Include(i => i.InvitedUser)
            .FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
    }

    public async Task<Invitation?> GetByTokenAsync(string token, CancellationToken cancellationToken = default)
    {
        return await _context.Invitations
            .Include(i => i.ChatRoom)
            .Include(i => i.InvitedByUser)
            .FirstOrDefaultAsync(i => i.InvitationToken == token, cancellationToken);
    }

    public async Task<IEnumerable<Invitation>> GetUserInvitationsAsync(Guid userId, InvitationStatus? status = null, CancellationToken cancellationToken = default)
    {
        var query = _context.Invitations
            .Include(i => i.ChatRoom)
            .Include(i => i.InvitedByUser)
            .Where(i => i.InvitedUserId == userId);

        if (status.HasValue)
        {
            query = query.Where(i => i.Status == status.Value);
        }

        return await query
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Invitation>> GetRoomInvitationsAsync(Guid roomId, CancellationToken cancellationToken = default)
    {
        return await _context.Invitations
            .Include(i => i.InvitedUser)
            .Include(i => i.InvitedByUser)
            .Where(i => i.ChatRoomId == roomId)
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Invitation>> GetSentInvitationsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.Invitations
            .Include(i => i.ChatRoom)
            .Include(i => i.InvitedUser)
            .Where(i => i.InvitedByUserId == userId)
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Invitation> AddAsync(Invitation invitation, CancellationToken cancellationToken = default)
    {
        await _context.Invitations.AddAsync(invitation, cancellationToken);
        return invitation;
    }

    public Task UpdateAsync(Invitation invitation, CancellationToken cancellationToken = default)
    {
        _context.Invitations.Update(invitation);
        return Task.CompletedTask;
    }

    public async Task<bool> HasPendingInvitationAsync(Guid roomId, Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.Invitations
            .AnyAsync(i => i.ChatRoomId == roomId &&
                          i.InvitedUserId == userId &&
                          i.Status == InvitationStatus.Pending, cancellationToken);
    }
}
