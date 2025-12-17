using Chat.Domain.Entities;
using Chat.Domain.Enums;

namespace Chat.Domain.Interfaces;

public interface IRoomMemberRepository
{
    Task<RoomMember?> GetAsync(Guid roomId, Guid userId, CancellationToken cancellationToken = default);
    Task<IEnumerable<RoomMember>> GetRoomMembersAsync(Guid roomId, CancellationToken cancellationToken = default);
    Task<RoomMember> AddAsync(RoomMember member, CancellationToken cancellationToken = default);
    Task UpdateAsync(RoomMember member, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid roomId, Guid userId, CancellationToken cancellationToken = default);
    Task<bool> IsMemberAsync(Guid roomId, Guid userId, CancellationToken cancellationToken = default);
    Task<MemberRole?> GetRoleAsync(Guid roomId, Guid userId, CancellationToken cancellationToken = default);
}
