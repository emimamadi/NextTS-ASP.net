using Microsoft.AspNetCore.Mvc;
using MyStore_2026_10_12.Contracts;
using MyStore_2026_10_12.Services;

namespace MyStore_2026_10_12.Controllers;

[ApiController]
[Route("products")]
[Produces("application/json")]
public sealed class ProductsController(IProductService productService) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("List store products")]
    [ProducesResponseType(typeof(IReadOnlyList<ProductResponse>), StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<ProductResponse>> GetAll(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Ok(productService.GetAll());
    }

    [HttpGet("{id:int}")]
    [EndpointSummary("Get a product by ID")]
    [ProducesResponseType(typeof(ProductResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<ProductResponse> GetById(int id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var product = productService.GetById(id);
        return product is null ? NotFound() : Ok(product);
    }

    [HttpPost]
    [EndpointSummary("Add a product to the store catalog")]
    [ProducesResponseType(typeof(ProductResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public ActionResult<ProductResponse> Create(
        CreateProductRequest request,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var product = productService.Create(request);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    [HttpPut("{id:int}")]
    [EndpointSummary("Replace a product in the store catalog")]
    [ProducesResponseType(typeof(ProductResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<ProductResponse> Update(
        int id,
        UpdateProductRequest request,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var product = productService.Update(id, request);
        return product is null ? NotFound() : Ok(product);
    }

    [HttpDelete("{id:int}")]
    [EndpointSummary("Remove a product from the store catalog")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Delete(int id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return productService.Delete(id) ? NoContent() : NotFound();
    }
}
