using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Application.Features.Auth.Login;
using FluentAssertions;

namespace ApplicationTests.Features.Auth;

public class LoginEndpointIntegrationTests : IClassFixture<LoginWebApplicationFactory>
{
    private readonly LoginWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public LoginEndpointIntegrationTests(LoginWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task PostLogin_ValidCredentials_ReturnsOkWithToken()
    {
        await _factory.SeedUserAsync("admin@mipyme.cu", "Admin123!");

        var response = await _client.PostAsJsonAsync(
            "/api/v1/auth/login",
            new { email = "admin@mipyme.cu", password = "Admin123!" });

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var payload = await response.Content.ReadFromJsonAsync<LoginResponse>();

        payload.Should().NotBeNull();
        payload!.AccessToken.Should().NotBeNullOrWhiteSpace();
        payload.ExpiresIn.Should().BeGreaterThan(0);
        payload.TokenType.Should().Be("Bearer");
    }

    [Fact]
    public async Task PostLogin_WrongPassword_ReturnsUnauthorizedWithGenericError()
    {
        await _factory.SeedUserAsync("vendedor@mipyme.cu", "Admin123!", "Vendedor");

        var response = await _client.PostAsJsonAsync(
            "/api/v1/auth/login",
            new { email = "vendedor@mipyme.cu", password = "Wrong123!" });

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        var payload = await response.Content.ReadFromJsonAsync<JsonElement>();

        payload.GetProperty("title").GetString().Should().Be("Auth.InvalidCredentials");
        payload.GetProperty("detail").GetString().Should().Be("Credenciales inválidas.");
        payload.TryGetProperty("email", out _).Should().BeFalse();
    }
}
