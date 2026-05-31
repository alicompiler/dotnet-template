using Domain.Products;

namespace GraphqlApi.Types;

[QueryType]
public static partial class Query
{
    public static async Task<IReadOnlyList<Product>> GetProductsAsync(
        IProductRepository repository,
        CancellationToken cancellationToken)
    {
        return await repository.GetAllAsync(cancellationToken);
    }

    public static async Task<Product?> GetProductByIdAsync(
        Guid id,
        IProductRepository repository,
        CancellationToken cancellationToken)
    {
        return await repository.GetByIdAsync(id, cancellationToken);
    }
}
