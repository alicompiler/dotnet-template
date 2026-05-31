namespace Domain.Products;

/// <summary>
/// Sample aggregate used to demonstrate the end-to-end template slice.
/// </summary>
public class Product
{
    public required Guid Id { get; set; }

    public required string Name { get; set; }

    public string? Description { get; set; }

    public decimal Price { get; set; }
}
