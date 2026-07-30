using Microsoft.AspNetCore.Mvc;
using OrderApi.Mongo.DTOs;
using OrderApi.Mongo.Services;

namespace OrderApi.Mongo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController(IOrderService orderService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<OrderResponse>>> GetAll(CancellationToken ct) =>
        Ok(await orderService.GetAllOrdersAsync(ct));

    [HttpGet("{id}")]
    public async Task<ActionResult<OrderResponse>> GetById(string id, CancellationToken ct)
    {
        var order = await orderService.GetOrderAsync(id, ct);
        return order is null ? NotFound() : Ok(order);
    }

    // DB-specific demo endpoint: GET /api/orders/search?productName=USB-C%20Cable
    // Shows a query that reaches INTO the embedded Items array.
    [HttpGet("search")]
    public async Task<ActionResult<List<OrderResponse>>> SearchByProduct(
        [FromQuery] string productName, CancellationToken ct) =>
        Ok(await orderService.GetOrdersByProductNameAsync(productName, ct));

    [HttpPost]
    public async Task<ActionResult<OrderResponse>> Create(CreateOrderRequest request, CancellationToken ct)
    {
        var created = await orderService.CreateOrderAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateStatus(string id, UpdateOrderStatusRequest request, CancellationToken ct)
    {
        var updated = await orderService.UpdateStatusAsync(id, request.Status, ct);
        return updated ? NoContent() : NotFound();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id, CancellationToken ct)
    {
        var deleted = await orderService.DeleteOrderAsync(id, ct);
        return deleted ? NoContent() : NotFound();
    }
}
