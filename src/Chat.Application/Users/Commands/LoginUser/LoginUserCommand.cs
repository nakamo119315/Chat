using Chat.Application.Common.Models;
using MediatR;

namespace Chat.Application.Users.Commands.LoginUser;

public record LoginUserCommand(string Email, string Password) : IRequest<AuthResult>;
