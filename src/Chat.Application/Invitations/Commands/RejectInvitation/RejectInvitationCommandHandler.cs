using Chat.Application.Common.Interfaces;
using Chat.Application.Common.Models;
using Chat.Domain.Interfaces;
using MediatR;

namespace Chat.Application.Invitations.Commands.RejectInvitation;

public class RejectInvitationCommandHandler : IRequestHandler<RejectInvitationCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public RejectInvitationCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<Result> Handle(RejectInvitationCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.UserId.HasValue)
        {
            return Result.Failure("User not authenticated");
        }

        var invitation = await _unitOfWork.Invitations.GetByIdAsync(request.InvitationId, cancellationToken);
        if (invitation == null)
        {
            return Result.Failure("Invitation not found");
        }

        if (invitation.InvitedUserId != _currentUserService.UserId.Value)
        {
            return Result.Failure("This invitation is for a different user");
        }

        try
        {
            invitation.Reject();
        }
        catch (InvalidOperationException ex)
        {
            return Result.Failure(ex.Message);
        }

        await _unitOfWork.Invitations.UpdateAsync(invitation, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
