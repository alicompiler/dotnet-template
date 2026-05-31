using Domain.Exceptions;
using Domain.Products;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using RestApi.Products;

namespace RestApi.Controllers;

[ApiController]
[Route("api/products")]
public sealed class ProductsController(IProductRepository repository) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProductResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var products = await repository.GetAllAsync(cancellationToken);
        return Ok(products.Select(ProductResponse.FromProduct).ToList());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProductResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var product = await repository.GetByIdAsync(id, cancellationToken)
            ?? throw new EntityNotFoundException($"Product '{id}' was not found.");

        return Ok(ProductResponse.FromProduct(product));
    }

    [HttpPost]
    public async Task<ActionResult<ProductResponse>> Create(
        CreateProductRequest request,
        IValidator<CreateProductRequest> validator,
        CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
        };

        var created = await repository.AddAsync(product, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = created.Id },
            ProductResponse.FromProduct(created));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await repository.DeleteAsync(id, cancellationToken);
        if (!deleted)
        {
            throw new EntityNotFoundException($"Product '{id}' was not found.");
        }

        return NoContent();
    }
}
