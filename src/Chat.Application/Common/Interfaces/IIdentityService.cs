using Chat.Application.Common.Models;

namespace Chat.Application.Common.Interfaces;

public interface IIdentityService
{
    Task<(Result Result, Guid UserId)> CreateUserAsync(string email, string password, string userName, string displayName);
    Task<Result> DeleteUserAsync(Guid userId);
    Task<AuthResult> AuthenticateAsync(string email, string password);
    Task<Result> ChangePasswordAsync(Guid userId, string currentPassword, string newPassword);
    Task<Result> ResetPasswordAsync(string email, string token, string newPassword);
    Task<string> GeneratePasswordResetTokenAsync(string email);
    Task<Result> ConfirmEmailAsync(Guid userId, string token);
    Task<string> GenerateEmailConfirmationTokenAsync(Guid userId);
    Task<AuthResult> RefreshTokenAsync(string refreshToken);
    Task RevokeRefreshTokenAsync(Guid userId);
}
