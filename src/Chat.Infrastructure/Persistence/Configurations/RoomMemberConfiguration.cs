using Chat.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Chat.Infrastructure.Persistence.Configurations;

public class RoomMemberConfiguration : IEntityTypeConfiguration<RoomMember>
{
    public void Configure(EntityTypeBuilder<RoomMember> builder)
    {
        builder.ToTable("RoomMembers");

        builder.HasKey(rm => rm.Id);

        builder.HasOne(rm => rm.ChatRoom)
            .WithMany(r => r.Members)
            .HasForeignKey(rm => rm.ChatRoomId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(rm => rm.User)
            .WithMany(u => u.RoomMemberships)
            .HasForeignKey(rm => rm.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(rm => new { rm.ChatRoomId, rm.UserId })
            .IsUnique();
    }
}
