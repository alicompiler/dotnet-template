using Data.Products;
using Domain.Products;
using Microsoft.EntityFrameworkCore;

namespace Data.Tests.Products;

[Collection(nameof(PostgresCollectionDefinition))]
public sealed class ProductRepositoryTests(PostgresContainerFixture fixture) : IAsyncLifetime
{
    /// <summary>Starts every test from an empty table so assertions are deterministic.</summary>
    public async Task InitializeAsync()
    {
        await using var context = fixture.CreateContext();
        await context.Products.ExecuteDeleteAsync();
    }

    public Task DisposeAsync()
    {
        return Task.CompletedTask;
    }

    [Fact]
    public async Task AddAsyncPersistsTheProduct()
    {
        var product = NewProduct("Keyboard");

        await using (var context = fixture.CreateContext())
        {
            var repository = new ProductRepository(context);
            await repository.AddAsync(product);
        }

        await using (var context = fixture.CreateContext())
        {
            var stored = await context.Products.SingleAsync(p => p.Id == product.Id);
            Assert.Equal("Keyboard", stored.Name);
            Assert.Equal(49.99m, stored.Price);
        }
    }

    [Fact]
    public async Task GetByIdAsyncReturnsNullWhenMissing()
    {
        await using var context = fixture.CreateContext();
        var repository = new ProductRepository(context);

        var result = await repository.GetByIdAsync(Guid.NewGuid());

        Assert.Null(result);
    }

    [Fact]
    public async Task GetByIdAsyncReturnsTheStoredProduct()
    {
        var product = NewProduct("Mouse");
        await SeedAsync(product);

        await using var context = fixture.CreateContext();
        var repository = new ProductRepository(context);

        var result = await repository.GetByIdAsync(product.Id);

        Assert.NotNull(result);
        Assert.Equal(product.Id, result.Id);
        Assert.Equal("Mouse", result.Name);
    }

    [Fact]
    public async Task GetAllAsyncReturnsProductsOrderedByName()
    {
        await SeedAsync(NewProduct("Monitor"), NewProduct("Cable"), NewProduct("Laptop"));

        await using var context = fixture.CreateContext();
        var repository = new ProductRepository(context);

        var products = await repository.GetAllAsync();

        Assert.Equal(["Cable", "Laptop", "Monitor"], products.Select(p => p.Name));
    }

    [Fact]
    public async Task DeleteAsyncRemovesTheProductAndReturnsTrue()
    {
        var product = NewProduct("Webcam");
        await SeedAsync(product);

        bool deleted;
        await using (var context = fixture.CreateContext())
        {
            var repository = new ProductRepository(context);
            deleted = await repository.DeleteAsync(product.Id);
        }

        Assert.True(deleted);

        await using var verifyContext = fixture.CreateContext();
        Assert.False(await verifyContext.Products.AnyAsync(p => p.Id == product.Id));
    }

    [Fact]
    public async Task DeleteAsyncReturnsFalseWhenMissing()
    {
        await using var context = fixture.CreateContext();
        var repository = new ProductRepository(context);

        var deleted = await repository.DeleteAsync(Guid.NewGuid());

        Assert.False(deleted);
    }

    private static Product NewProduct(string name)
    {
        return new Product
        {
            Id = Guid.NewGuid(),
            Name = name,
            Description = $"{name} description",
            Price = 49.99m,
        };
    }

    private async Task SeedAsync(params Product[] products)
    {
        await using var context = fixture.CreateContext();
        context.Products.AddRange(products);
        await context.SaveChangesAsync();
    }
}
