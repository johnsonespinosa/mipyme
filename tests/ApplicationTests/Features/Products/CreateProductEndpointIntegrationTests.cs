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
    public async Task CreateProduct_DuplicateSku_Returns409()
    {
        const string email = "admin-products-duplicate@mipyme.cu";
        await _factory.SeedUserAsync(email, "Admin123!", "Administrador");
        var token = await LoginAsync(email);

        var categoryId = await CreateCategoryAsync(token);
        const string sku = "DUPLICATE-SKU-001";

        // First create
        var firstResponse = await PostJsonAsync("/api/v1/products", new
        {
            categoryId,
            name = "First Product",
            description = "Test",
            price = 10m,
            sku
        }, token);

        firstResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        // Duplicate SKU
        var secondResponse = await PostJsonAsync("/api/v1/products", new
        {
            categoryId,
            name = "Second Product",
            description = "Test",
            price = 20m,
            sku
        }, token);

        secondResponse.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var problem = await secondResponse.Content.ReadFromJsonAsync<JsonElement>();
        problem.GetProperty("title").GetString().Should().Be("Product.SkuAlreadyExists");
        problem.GetProperty("detail").GetString().Should().Be($"A product with SKU '{sku}' already exists.");
    }

    [Fact]
    public async Task CreateProduct_EmptySku_Returns400()
    {
        const string email = "admin-products-empty-sku@mipyme.cu";
        await _factory.SeedUserAsync(email, "Admin123!", "Administrador");
        var token = await LoginAsync(email);

        var categoryId = await CreateCategoryAsync(token);

        var response = await PostJsonAsync("/api/v1/products", new
        {
            categoryId,
            name = "Product Without SKU",
            description = "Test",
            price = 10m,
            sku = ""
        }, token);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        problem.GetProperty("title").GetString().Should().Be("Validation.General");

        // errors array exists
        var errors = problem.GetProperty("errors");
        errors.ValueKind.Should().Be(JsonValueKind.Array);
        errors.GetArrayLength().Should().BeGreaterThan(0);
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
