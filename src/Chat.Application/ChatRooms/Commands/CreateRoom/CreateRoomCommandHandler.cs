using Chat.Application.Common.Interfaces;
using Chat.Application.Common.Models;
using Chat.Domain.Entities;
using Chat.Domain.Enums;
using Chat.Domain.Interfaces;
using MediatR;

namespace Chat.Application.ChatRooms.Commands.CreateRoom;

public class CreateRoomCommandHandler : IRequestHandler<CreateRoomCommand, Result<ChatRoomDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public CreateRoomCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<Result<ChatRoomDto>> Handle(CreateRoomCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.UserId.HasValue)
        {
            return Result<ChatRoomDto>.Failure("User not authenticated");
        }

        var userId = _currentUserService.UserId.Value;

        var room = ChatRoom.Create(request.Name, request.RoomType, userId, request.Description);
        await _unitOfWork.ChatRooms.AddAsync(room, cancellationToken);

        var ownerMember = RoomMember.Create(room.Id, userId, MemberRole.Owner);
        await _unitOfWork.RoomMembers.AddAsync(ownerMember, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<ChatRoomDto>.Success(ChatRoomDto.FromEntity(room, 1));
    }
}
