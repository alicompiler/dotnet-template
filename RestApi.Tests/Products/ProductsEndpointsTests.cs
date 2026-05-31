using System.Net;
using System.Net.Http.Json;
using Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RestApi.Products;

namespace RestApi.Tests.Products;

public sealed class ProductsEndpointsTests(PostgresApiFactory factory)
    : IClassFixture<PostgresApiFactory>, IAsyncLifetime
{
    private readonly HttpClient _client = factory.CreateClient();

    /// <summary>Starts every test from an empty table so assertions are deterministic.</summary>
    public async Task InitializeAsync()
    {
        using var scope = factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await context.Products.ExecuteDeleteAsync();
    }

    public Task DisposeAsync()
    {
        return Task.CompletedTask;
    }

    [Fact]
    public async Task PostCreatesProductAndGetByIdReturnsIt()
    {
        var request = new CreateProductRequest("Desk", "Standing desk", 199.95m);

        var createResponse = await _client.PostAsJsonAsync("/api/products", request);

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var created = await createResponse.Content.ReadFromJsonAsync<ProductResponse>();
        Assert.NotNull(created);
        Assert.Equal("Desk", created.Name);
        Assert.NotEqual(Guid.Empty, created.Id);

        var fetched = await _client.GetFromJsonAsync<ProductResponse>($"/api/products/{created.Id}");
        Assert.NotNull(fetched);
        Assert.Equal(created.Id, fetched.Id);
        Assert.Equal(199.95m, fetched.Price);
    }

    [Fact]
    public async Task GetByIdReturnsNotFoundForUnknownId()
    {
        var response = await _client.GetAsync($"/api/products/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task PostReturnsBadRequestWhenNameIsMissing()
    {
        var request = new CreateProductRequest(string.Empty, null, 10m);

        var response = await _client.PostAsJsonAsync("/api/products", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetAllReturnsCreatedProducts()
    {
        await _client.PostAsJsonAsync("/api/products", new CreateProductRequest("Chair", null, 89m));
        await _client.PostAsJsonAsync("/api/products", new CreateProductRequest("Lamp", null, 25m));

        var products = await _client.GetFromJsonAsync<List<ProductResponse>>("/api/products");

        Assert.NotNull(products);
        Assert.Equal(2, products.Count);
        Assert.Contains(products, p => p.Name == "Chair");
        Assert.Contains(products, p => p.Name == "Lamp");
    }

    [Fact]
    public async Task DeleteRemovesTheProduct()
    {
        var created = await (await _client.PostAsJsonAsync(
            "/api/products",
            new CreateProductRequest("Webcam", null, 60m))).Content.ReadFromJsonAsync<ProductResponse>();
        Assert.NotNull(created);

        var deleteResponse = await _client.DeleteAsync($"/api/products/{created.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var getResponse = await _client.GetAsync($"/api/products/{created.Id}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }
}
