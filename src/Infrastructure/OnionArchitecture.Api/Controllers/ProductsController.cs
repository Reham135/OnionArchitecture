using Microsoft.AspNetCore.Mvc;
using OnionArchitecture.Application.DTOs;
using OnionArchitecture.Application.Interfaces;

namespace OnionArchitecture.Api.Controllers;

/// <summary>
/// REST API Controller for Products.
///
/// ONION ARCHITECTURE - INFRASTRUCTURE LAYER
/// ══════════════════════════════════════════
/// Controllers are part of the Infrastructure (outer) layer.
/// They translate HTTP requests to application service calls.
///
/// ┌─────────────────────────────────────────────────────────┐
/// │  COMPARISON:                                            │
/// │                                                         │
/// │  HEXAGONAL: Called "Primary Adapter" / "Driving Adapter"│
/// │             Emphasizes that it "drives" the application │
/// │                                                         │
/// │  ONION:     Just called "Controller"                    │
/// │             Part of Infrastructure layer                │
/// └─────────────────────────────────────────────────────────┘
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductResponse>>> GetAll()
    {
        var products = await _productService.GetAllProductsAsync();
        return Ok(products);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProductResponse>> GetById(Guid id)
    {
        var product = await _productService.GetProductAsync(id);
        return Ok(product);
    }

    [HttpPost]
    public async Task<ActionResult<ProductResponse>> Create([FromBody] CreateProductRequest request)
    {
        var product = await _productService.CreateProductAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    [HttpPatch("{id:guid}/stock")]
    public async Task<ActionResult<ProductResponse>> UpdateStock(
        Guid id,
        [FromBody] UpdateStockRequest request)
    {
        var product = await _productService.UpdateStockAsync(id, request.QuantityChange);
        return Ok(product);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _productService.DeleteProductAsync(id);
        return NoContent();
    }
}
