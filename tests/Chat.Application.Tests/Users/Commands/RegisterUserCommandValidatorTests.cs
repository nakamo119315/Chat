using Chat.Application.Users.Commands.RegisterUser;
using FluentAssertions;
using FluentValidation.TestHelper;

namespace Chat.Application.Tests.Users.Commands;

public class RegisterUserCommandValidatorTests
{
    private readonly RegisterUserCommandValidator _validator = new();

    [Fact]
    public void Validate_WhenValidCommand_ShouldNotHaveErrors()
    {
        // Arrange
        var command = new RegisterUserCommand(
            "test@example.com",
            "Password123",
            "testuser",
            "Test User"
        );

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("")]
    [InlineData("invalid")]
    [InlineData("@example.com")]
    public void Validate_WhenInvalidEmail_ShouldHaveError(string email)
    {
        // Arrange
        var command = new RegisterUserCommand(email, "Password123", "testuser", "Test User");

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Theory]
    [InlineData("")]
    [InlineData("short")]
    [InlineData("nouppercase1")]
    [InlineData("NOLOWERCASE1")]
    [InlineData("NoNumber")]
    public void Validate_WhenInvalidPassword_ShouldHaveError(string password)
    {
        // Arrange
        var command = new RegisterUserCommand("test@example.com", password, "testuser", "Test User");

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Password);
    }

    [Theory]
    [InlineData("")]
    [InlineData("ab")]
    [InlineData("user name with spaces")]
    [InlineData("user@name")]
    public void Validate_WhenInvalidUserName_ShouldHaveError(string userName)
    {
        // Arrange
        var command = new RegisterUserCommand("test@example.com", "Password123", userName, "Test User");

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.UserName);
    }

    [Fact]
    public void Validate_WhenEmptyDisplayName_ShouldHaveError()
    {
        // Arrange
        var command = new RegisterUserCommand("test@example.com", "Password123", "testuser", "");

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.DisplayName);
    }
}
