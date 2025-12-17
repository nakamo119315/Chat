using Chat.Application.Common.Interfaces;
using Chat.Application.Common.Models;
using Chat.Domain.Enums;
using Chat.Domain.Interfaces;
using MediatR;

namespace Chat.Application.ChatRooms.Commands.DeleteRoom;

public class DeleteRoomCommandHandler : IRequestHandler<DeleteRoomCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public DeleteRoomCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<Result> Handle(DeleteRoomCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.UserId.HasValue)
        {
            return Result.Failure("User not authenticated");
        }

        var userId = _currentUserService.UserId.Value;

        var room = await _unitOfWork.ChatRooms.GetByIdAsync(request.RoomId, cancellationToken);
        if (room == null)
        {
            return Result.Failure("Room not found");
        }

        var role = await _unitOfWork.RoomMembers.GetRoleAsync(request.RoomId, userId, cancellationToken);
        if (role != MemberRole.Owner)
        {
            return Result.Failure("Only the owner can delete the room");
        }

        await _unitOfWork.ChatRooms.DeleteAsync(request.RoomId, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
