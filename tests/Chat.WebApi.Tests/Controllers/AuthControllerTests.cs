using System.Net;
using System.Net.Http.Json;
using Chat.Application.Users.Commands.RegisterUser;
using Chat.Application.Users.Commands.LoginUser;
using FluentAssertions;

namespace Chat.WebApi.Tests.Controllers;

public class AuthControllerTests : IClassFixture<CustomWebApplicationFactory<Program>>
{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactory<Program> _factory;

    public AuthControllerTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Register_WithValidData_ShouldReturnSuccess()
    {
        // Arrange
        var command = new RegisterUserCommand(
            $"test{Guid.NewGuid():N}@example.com",
            "Password123!", // 8+ chars, upper, lower, number
            $"testuser{Guid.NewGuid():N}",
            "Test User"
        );

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/register", command);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Register_WithInvalidEmail_ShouldReturnBadRequest()
    {
        // Arrange
        var command = new RegisterUserCommand(
            "invalid-email",
            "Password123!",
            "testuser",
            "Test User"
        );

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/register", command);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Register_WithWeakPassword_ShouldReturnBadRequest()
    {
        // Arrange
        var command = new RegisterUserCommand(
            "test@example.com",
            "weak",
            "testuser",
            "Test User"
        );

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/register", command);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Login_WithInvalidCredentials_ShouldReturnUnauthorized()
    {
        // Arrange
        var command = new LoginUserCommand(
            "nonexistent@example.com",
            "Password123!"
        );

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/login", command);

        // Assert
        response.StatusCode.Should().BeOneOf(HttpStatusCode.Unauthorized, HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Login_WithValidCredentials_ShouldReturnToken()
    {
        // Arrange - First register a user
        var email = $"login{Guid.NewGuid():N}@example.com";
        var password = "Password123!";
        var userName = $"loginuser{Guid.NewGuid():N}";

        var registerCommand = new RegisterUserCommand(email, password, userName, "Login Test User");
        var registerResponse = await _client.PostAsJsonAsync("/api/auth/register", registerCommand);
        registerResponse.EnsureSuccessStatusCode();

        // Act - Then try to login
        var loginCommand = new LoginUserCommand(email, password);
        var response = await _client.PostAsJsonAsync("/api/auth/login", loginCommand);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("accessToken");
    }
}
