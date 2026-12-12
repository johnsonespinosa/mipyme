using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using ApplicationTests.Features.Auth;
using FluentAssertions;

namespace ApplicationTests.Features.Categories;

public class CreateCategoryEndpointIntegrationTests : IClassFixture<LoginWebApplicationFactory>
{
    private readonly LoginWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public CreateCategoryEndpointIntegrationTests(LoginWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task CreateCategory_WithAdmin_Returns201WithLocation()
    {
        const string email = "admin-categories-201@mipyme.cu";
        await _factory.SeedUserAsync(email, "Admin123!", "Administrador");
        var token = await LoginAsync(email);

        var response = await PostJsonAsync("/api/v1/categories", new
        {
            name = $"Categoria integración {Guid.NewGuid():N}",
            description = "Creada en test"
        }, token);

        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var bodyId = await response.Content.ReadFromJsonAsync<Guid>();
        response.Headers.Location.Should().NotBeNull();
        response.Headers.Location!.OriginalString.Should().Be($"/api/v1/categories/{bodyId}");

        var getResponse = await _client.GetAsync(response.Headers.Location);
        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var category = await getResponse.Content.ReadFromJsonAsync<JsonElement>();
        category.GetProperty("id").GetGuid().Should().Be(bodyId);
    }

    [Fact]
    public async Task CreateCategory_WithCliente_Returns403()
    {
        const string email = "cliente-categories-403@mipyme.cu";
        await _factory.SeedUserAsync(email, "Admin123!", "Cliente");
        var token = await LoginAsync(email);

        var response = await PostJsonAsync("/api/v1/categories", new
        {
            name = $"Categoria sin permiso {Guid.NewGuid():N}",
            description = "No debe crearse"
        }, token);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    private async Task<string> LoginAsync(string email)
    {
        var response = await _client.PostAsJsonAsync(
            "/api/v1/auth/login",
            new { email, password = "Admin123!" });

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var payload = await response.Content.ReadFromJsonAsync<JsonElement>();
        return payload.GetProperty("accessToken").GetString()!;
    }

    private async Task<HttpResponseMessage> PostJsonAsync(string path, object body, string token)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, path)
        {
            Content = JsonContent.Create(body)
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        return await _client.SendAsync(request);
    }
}
