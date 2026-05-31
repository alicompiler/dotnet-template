using Domain.Exceptions;
using Domain.Products;
using FluentValidation;
using GraphqlApi.Products;

namespace GraphqlApi.Types;

[MutationType]
public static partial class Mutation
{
    public static async Task<Product> AddProductAsync(
        CreateProductInput input,
        IValidator<CreateProductInput> validator,
        IProductRepository repository,
        CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(input, cancellationToken);

        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = input.Name,
            Description = input.Description,
            Price = input.Price,
        };

        return await repository.AddAsync(product, cancellationToken);
    }

    public static async Task<bool> DeleteProductAsync(
        Guid id,
        IProductRepository repository,
        CancellationToken cancellationToken)
    {
        var deleted = await repository.DeleteAsync(id, cancellationToken);
        if (!deleted)
        {
            throw new EntityNotFoundException($"Product '{id}' was not found.");
        }

        return true;
    }
}
