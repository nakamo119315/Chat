using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Chat.Application.Users.Commands.RegisterUser;
using Chat.Application.Users.Commands.LoginUser;
using Chat.Domain.Enums;
using FluentAssertions;
using System.Text.Json;

namespace Chat.WebApi.Tests.Controllers;

public class RoomsControllerTests : IClassFixture<CustomWebApplicationFactory<Program>>
{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactory<Program> _factory;

    public RoomsControllerTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    private async Task<string> GetAuthTokenAsync()
    {
        var email = $"roomtest{Guid.NewGuid():N}@example.com";
        var password = "Password123!";
        var userName = $"roomtestuser{Guid.NewGuid():N}";

        var registerCommand = new RegisterUserCommand(email, password, userName, "Room Test User");
        await _client.PostAsJsonAsync("/api/auth/register", registerCommand);

        var loginCommand = new LoginUserCommand(email, password);
        var response = await _client.PostAsJsonAsync("/api/auth/login", loginCommand);
        var content = await response.Content.ReadAsStringAsync();

        using var doc = JsonDocument.Parse(content);
        if (doc.RootElement.TryGetProperty("accessToken", out var tokenElement))
        {
            return tokenElement.GetString() ?? string.Empty;
        }

        return string.Empty;
    }

    [Fact]
    public async Task CreateRoom_WhenAuthenticated_ShouldReturnCreated()
    {
        // Arrange
        var token = await GetAuthTokenAsync();
        using var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var request = new { Name = "Test Room", RoomType = RoomType.Open, Description = "Test Description" };

        // Act
        var response = await client.PostAsJsonAsync("/api/rooms", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task CreateRoom_WhenNotAuthenticated_ShouldReturnUnauthorized()
    {
        // Arrange
        using var client = _factory.CreateClient();
        var request = new { Name = "Test Room", RoomType = RoomType.Open };

        // Act
        var response = await client.PostAsJsonAsync("/api/rooms", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetOpenRooms_WhenAuthenticated_ShouldReturnOk()
    {
        // Arrange
        var token = await GetAuthTokenAsync();
        using var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await client.GetAsync("/api/rooms/open");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetMyRooms_WhenAuthenticated_ShouldReturnOk()
    {
        // Arrange
        var token = await GetAuthTokenAsync();
        using var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await client.GetAsync("/api/rooms/my");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetMyRooms_WhenNotAuthenticated_ShouldReturnUnauthorized()
    {
        // Arrange
        using var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync("/api/rooms/my");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
