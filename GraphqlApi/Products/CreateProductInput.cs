namespace GraphqlApi.Products;

public sealed record CreateProductInput(string Name, string? Description, decimal Price);
