using Chat.Domain.Entities;
using Chat.Domain.Enums;

namespace Chat.Domain.Interfaces;

public interface IInvitationRepository
{
    Task<Invitation?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Invitation?> GetByTokenAsync(string token, CancellationToken cancellationToken = default);
    Task<IEnumerable<Invitation>> GetUserInvitationsAsync(Guid userId, InvitationStatus? status = null, CancellationToken cancellationToken = default);
    Task<IEnumerable<Invitation>> GetRoomInvitationsAsync(Guid roomId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Invitation>> GetSentInvitationsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<Invitation> AddAsync(Invitation invitation, CancellationToken cancellationToken = default);
    Task UpdateAsync(Invitation invitation, CancellationToken cancellationToken = default);
    Task<bool> HasPendingInvitationAsync(Guid roomId, Guid userId, CancellationToken cancellationToken = default);
}
