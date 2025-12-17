namespace Chat.Application.Common.Models;

public class AuthResult : Result
{
    public string? AccessToken { get; }
    public string? RefreshToken { get; }
    public DateTime? ExpiresAt { get; }
    public UserDto? User { get; }

    private AuthResult(bool succeeded, string? accessToken, string? refreshToken, DateTime? expiresAt, UserDto? user, IEnumerable<string> errors)
        : base(succeeded, errors)
    {
        AccessToken = accessToken;
        RefreshToken = refreshToken;
        ExpiresAt = expiresAt;
        User = user;
    }

    public static AuthResult Success(string accessToken, string refreshToken, DateTime expiresAt, UserDto user)
    {
        return new AuthResult(true, accessToken, refreshToken, expiresAt, user, Array.Empty<string>());
    }

    public new static AuthResult Failure(string error)
    {
        return new AuthResult(false, null, null, null, null, new[] { error });
    }

    public new static AuthResult Failure(IEnumerable<string> errors)
    {
        return new AuthResult(false, null, null, null, null, errors);
    }
}
