using Chat.Application.Common.Interfaces;
using Chat.Application.Common.Models;
using Chat.Domain.Entities;
using Chat.Domain.Interfaces;
using MediatR;

namespace Chat.Application.Users.Commands.RegisterUser;

public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, Result<UserDto>>
{
    private readonly IIdentityService _identityService;
    private readonly IUnitOfWork _unitOfWork;

    public RegisterUserCommandHandler(IIdentityService identityService, IUnitOfWork unitOfWork)
    {
        _identityService = identityService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<UserDto>> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        if (await _unitOfWork.Users.EmailExistsAsync(request.Email, cancellationToken))
        {
            return Result<UserDto>.Failure("Email is already registered");
        }

        if (await _unitOfWork.Users.UserNameExistsAsync(request.UserName, cancellationToken))
        {
            return Result<UserDto>.Failure("Username is already taken");
        }

        var (result, userId) = await _identityService.CreateUserAsync(
            request.Email,
            request.Password,
            request.UserName,
            request.DisplayName);

        if (!result.Succeeded)
        {
            return Result<UserDto>.Failure(result.Errors);
        }

        var user = User.Create(request.Email, request.UserName, request.DisplayName, request.ProfileImageUrl);

        var domainUserType = user.GetType();
        var idProperty = domainUserType.GetProperty("Id");
        idProperty?.SetValue(user, userId);

        await _unitOfWork.Users.AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<UserDto>.Success(UserDto.FromEntity(user));
    }
}
