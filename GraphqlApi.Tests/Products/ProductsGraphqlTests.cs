using System.Net.Http.Json;
using System.Text.Json;
using Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace GraphqlApi.Tests.Products;

public sealed class ProductsGraphqlTests(PostgresApiFactory factory)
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
    public async Task AddProductMutationCreatesProductReturnedByQuery()
    {
        var id = await CreateProductAsync("Phone", 699.0m);
        Assert.NotEqual(Guid.Empty, id);

        var data = await ExecuteAsync("{ products { id name price } }");

        var products = data.GetProperty("products");
        Assert.Equal(1, products.GetArrayLength());
        Assert.Equal("Phone", products[0].GetProperty("name").GetString());
    }

    [Fact]
    public async Task ProductByIdReturnsTheCreatedProduct()
    {
        var id = await CreateProductAsync("Tablet", 399.0m);

        var data = await ExecuteAsync($$"""{ productById(id: "{{id}}") { id name } }""");

        Assert.Equal(id.ToString(), data.GetProperty("productById").GetProperty("id").GetString());
        Assert.Equal("Tablet", data.GetProperty("productById").GetProperty("name").GetString());
    }

    [Fact]
    public async Task AddProductMutationReturnsValidationErrorForEmptyName()
    {
        var response = await PostAsync("""mutation { addProduct(input: { name: "", price: 1.0 }) { id } }""");

        Assert.True(response.TryGetProperty("errors", out var errors));
        Assert.Equal(
            "VALIDATION_ERROR",
            errors[0].GetProperty("extensions").GetProperty("code").GetString());
    }

    [Fact]
    public async Task DeleteProductMutationRemovesTheProduct()
    {
        var id = await CreateProductAsync("Monitor", 250.0m);

        var deleteData = await ExecuteAsync($$"""mutation { deleteProduct(id: "{{id}}") }""");
        Assert.True(deleteData.GetProperty("deleteProduct").GetBoolean());

        var data = await ExecuteAsync($$"""{ productById(id: "{{id}}") { id } }""");
        Assert.Equal(JsonValueKind.Null, data.GetProperty("productById").ValueKind);
    }

    private async Task<Guid> CreateProductAsync(string name, decimal price)
    {
        var data = await ExecuteAsync(
            $$"""mutation { addProduct(input: { name: "{{name}}", price: {{price}} }) { id } }""");

        return Guid.Parse(data.GetProperty("addProduct").GetProperty("id").GetString()!);
    }

    /// <summary>Sends a GraphQL request and asserts there were no errors, returning the <c>data</c> payload.</summary>
    /// <param name="query">The GraphQL query or mutation document to execute.</param>
    private async Task<JsonElement> ExecuteAsync(string query)
    {
        var body = await PostAsync(query);
        Assert.False(body.TryGetProperty("errors", out _), $"Unexpected GraphQL errors: {body}");
        return body.GetProperty("data");
    }

    private async Task<JsonElement> PostAsync(string query)
    {
        var response = await _client.PostAsJsonAsync("/graphql", new { query });
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<JsonElement>();
    }
}
