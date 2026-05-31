namespace RestApi.Products;

public sealed record CreateProductRequest(string Name, string? Description, decimal Price);
