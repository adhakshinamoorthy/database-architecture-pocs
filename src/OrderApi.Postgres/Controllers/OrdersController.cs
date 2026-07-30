using Microsoft.AspNetCore.Mvc;
using OrderApi.Postgres.DTOs;
using OrderApi.Postgres.Services;

namespace OrderApi.Postgres.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController(IOrderService orderService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<OrderResponse>>> GetAll(CancellationToken ct) =>
        Ok(await orderService.GetAllOrdersAsync(ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<OrderResponse>> GetById(Guid id, CancellationToken ct)
    {
        var order = await orderService.GetOrderAsync(id, ct);
        return order is null ? NotFound() : Ok(order);
    }

    // DB-specific demo endpoint: GET /api/orders/search?key=priority&value=high
    // Shows a query that reaches INTO the Postgres jsonb Metadata column.
    [HttpGet("search")]
    public async Task<ActionResult<List<OrderResponse>>> SearchByMetadata(
        [FromQuery] string key, [FromQuery] string value, CancellationToken ct) =>
        Ok(await orderService.GetOrdersByMetadataAsync(key, value, ct));

    [HttpPost]
    public async Task<ActionResult<OrderResponse>> Create(CreateOrderRequest request, CancellationToken ct)
    {
        var created = await orderService.CreateOrderAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, UpdateOrderStatusRequest request, CancellationToken ct)
    {
        var updated = await orderService.UpdateStatusAsync(id, request.Status, ct);
        return updated ? NoContent() : NotFound();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var deleted = await orderService.DeleteOrderAsync(id, ct);
        return deleted ? NoContent() : NotFound();
    }
}
