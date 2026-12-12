using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using ApplicationTests.Features.Auth;
using FluentAssertions;

namespace ApplicationTests.Features.Products;

public class CreateProductEndpointIntegrationTests : IClassFixture<LoginWebApplicationFactory>
{
    private readonly LoginWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public CreateProductEndpointIntegrationTests(LoginWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task CreateProduct_WithAdmin_Returns201WithLocation()
    {
        const string email = "admin-products-201@mipyme.cu";
        await _factory.SeedUserAsync(email, "Admin123!", "Administrador");
        var token = await LoginAsync(email);

        var categoryId = await CreateCategoryAsync(token);

        var response = await PostJsonAsync("/api/v1/products", new
        {
            categoryId,
            name = "Producto integración",
            description = "Creado en test",
            price = 12.34m,
            sku = $"INT-PROD-{Guid.NewGuid():N}"
        }, token);

        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var bodyId = await response.Content.ReadFromJsonAsync<Guid>();
        response.Headers.Location.Should().NotBeNull();
        response.Headers.Location!.OriginalString.Should().Be($"/api/v1/products/{bodyId}");

        var getResponse = await _client.GetAsync(response.Headers.Location);
        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var product = await getResponse.Content.ReadFromJsonAsync<JsonElement>();
        product.GetProperty("id").GetGuid().Should().Be(bodyId);
    }

    [Fact]
    public async Task CreateProduct_WithCliente_Returns403()
    {
        const string email = "cliente-products-403@mipyme.cu";
        await _factory.SeedUserAsync(email, "Admin123!", "Cliente");
        var token = await LoginAsync(email);

        var response = await PostJsonAsync("/api/v1/products", new
        {
            categoryId = Guid.NewGuid(),
            name = "Producto sin permiso",
            description = "No debe crearse",
            price = 1m,
            sku = $"INT-DENIED-{Guid.NewGuid():N}"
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

    private async Task<Guid> CreateCategoryAsync(string token)
    {
        var response = await PostJsonAsync("/api/v1/categories", new
        {
            name = $"Categoria producto {Guid.NewGuid():N}",
            description = "Setup"
        }, token);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        return await response.Content.ReadFromJsonAsync<Guid>();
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
