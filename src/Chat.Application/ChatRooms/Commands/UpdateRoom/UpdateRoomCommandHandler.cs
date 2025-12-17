using Chat.Application.Common.Interfaces;
using Chat.Application.Common.Models;
using Chat.Domain.Interfaces;
using MediatR;

namespace Chat.Application.ChatRooms.Commands.UpdateRoom;

public class UpdateRoomCommandHandler : IRequestHandler<UpdateRoomCommand, Result<ChatRoomDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public UpdateRoomCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<Result<ChatRoomDto>> Handle(UpdateRoomCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.UserId.HasValue)
        {
            return Result<ChatRoomDto>.Failure("User not authenticated");
        }

        var userId = _currentUserService.UserId.Value;

        var room = await _unitOfWork.ChatRooms.GetByIdWithMembersAsync(request.RoomId, cancellationToken);
        if (room == null)
        {
            return Result<ChatRoomDto>.Failure("Room not found");
        }

        try
        {
            room.UpdateName(request.Name, userId);
            room.UpdateDescription(request.Description, userId);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Result<ChatRoomDto>.Failure(ex.Message);
        }

        await _unitOfWork.ChatRooms.UpdateAsync(room, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<ChatRoomDto>.Success(ChatRoomDto.FromEntity(room));
    }
}
