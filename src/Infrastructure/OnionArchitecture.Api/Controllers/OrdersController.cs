using Microsoft.AspNetCore.Mvc;
using OnionArchitecture.Application.DTOs;
using OnionArchitecture.Application.Interfaces;

namespace OnionArchitecture.Api.Controllers;

/// <summary>
/// REST API Controller for Orders.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrderResponse>>> GetAll()
    {
        var orders = await _orderService.GetAllOrdersAsync();
        return Ok(orders);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<OrderResponse>> GetById(Guid id)
    {
        var order = await _orderService.GetOrderAsync(id);
        return Ok(order);
    }

    [HttpPost]
    public async Task<ActionResult<OrderResponse>> Create([FromBody] CreateOrderRequest request)
    {
        var order = await _orderService.CreateOrderAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
    }

    [HttpPost("{id:guid}/confirm")]
    public async Task<ActionResult<OrderResponse>> Confirm(Guid id)
    {
        var order = await _orderService.ConfirmOrderAsync(id);
        return Ok(order);
    }

    [HttpPost("{id:guid}/cancel")]
    public async Task<ActionResult<OrderResponse>> Cancel(Guid id)
    {
        var order = await _orderService.CancelOrderAsync(id);
        return Ok(order);
    }

    [HttpPost("{id:guid}/ship")]
    public async Task<ActionResult<OrderResponse>> Ship(Guid id)
    {
        var order = await _orderService.ShipOrderAsync(id);
        return Ok(order);
    }
}
