using FluentValidation;

namespace Chat.Application.ChatRooms.Commands.CreateRoom;

public class CreateRoomCommandValidator : AbstractValidator<CreateRoomCommand>
{
    public CreateRoomCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Room name is required")
            .MinimumLength(2).WithMessage("Room name must be at least 2 characters")
            .MaximumLength(100).WithMessage("Room name must not exceed 100 characters");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Description must not exceed 500 characters")
            .When(x => x.Description != null);

        RuleFor(x => x.RoomType)
            .IsInEnum().WithMessage("Invalid room type");
    }
}
