using Chat.Domain.Entities;
using Chat.Domain.Enums;

namespace Chat.Domain.Interfaces;

public interface IChatRoomRepository
{
    Task<ChatRoom?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ChatRoom?> GetByIdWithMembersAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<ChatRoom>> GetUserRoomsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IEnumerable<ChatRoom>> GetOpenRoomsAsync(int skip = 0, int take = 20, CancellationToken cancellationToken = default);
    Task<IEnumerable<ChatRoom>> SearchOpenRoomsAsync(string searchTerm, CancellationToken cancellationToken = default);
    Task<ChatRoom> AddAsync(ChatRoom room, CancellationToken cancellationToken = default);
    Task UpdateAsync(ChatRoom room, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<int> GetMemberCountAsync(Guid roomId, CancellationToken cancellationToken = default);
}
