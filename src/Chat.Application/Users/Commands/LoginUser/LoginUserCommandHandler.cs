using Chat.Application.Common.Interfaces;
using Chat.Application.Common.Models;
using Chat.Domain.Interfaces;
using MediatR;

namespace Chat.Application.Users.Commands.LoginUser;

public class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, AuthResult>
{
    private readonly IIdentityService _identityService;
    private readonly IUnitOfWork _unitOfWork;

    public LoginUserCommandHandler(IIdentityService identityService, IUnitOfWork unitOfWork)
    {
        _identityService = identityService;
        _unitOfWork = unitOfWork;
    }

    public async Task<AuthResult> Handle(LoginUserCommand request, CancellationToken cancellationToken)
    {
        var result = await _identityService.AuthenticateAsync(request.Email, request.Password);

        if (result.Succeeded && result.User != null)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(result.User.Id, cancellationToken);
            if (user != null)
            {
                user.SetOnlineStatus(true);
                await _unitOfWork.Users.UpdateAsync(user, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
        }

        return result;
    }
}
