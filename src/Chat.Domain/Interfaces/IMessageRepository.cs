using Chat.Domain.Entities;

namespace Chat.Domain.Interfaces;

public interface IMessageRepository
{
    Task<Message?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Message>> GetRoomMessagesAsync(Guid roomId, int skip = 0, int take = 50, CancellationToken cancellationToken = default);
    Task<IEnumerable<Message>> GetMessagesAfterAsync(Guid roomId, DateTime after, CancellationToken cancellationToken = default);
    Task<Message> AddAsync(Message message, CancellationToken cancellationToken = default);
    Task UpdateAsync(Message message, CancellationToken cancellationToken = default);
    Task<int> GetUnreadCountAsync(Guid roomId, Guid userId, DateTime lastReadAt, CancellationToken cancellationToken = default);
}
