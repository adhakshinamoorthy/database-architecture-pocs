using Microsoft.AspNetCore.Mvc;
using OrderApi.Mssql.DTOs;
using OrderApi.Mssql.Services;

namespace OrderApi.Mssql.Controllers;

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

    // DB-specific demo endpoint: GET /api/orders/{id}/history
    // Every row-version SQL Server has ever kept for this order, oldest first - no audit
    // logging code involved, just the temporal table doing its job.
    [HttpGet("{id:guid}/history")]
    public async Task<ActionResult<List<OrderHistoryEntryResponse>>> GetHistory(Guid id, CancellationToken ct) =>
        Ok(await orderService.GetOrderHistoryAsync(id, ct));

    // DB-specific demo endpoint: GET /api/orders/{id}/as-of?timestamp=2026-07-01T00:00:00Z
    // What this order looked like at a specific point in time.
    [HttpGet("{id:guid}/as-of")]
    public async Task<ActionResult<OrderResponse>> GetAsOf(
        Guid id, [FromQuery] DateTime timestamp, CancellationToken ct)
    {
        var order = await orderService.GetOrderAsOfAsync(id, timestamp, ct);
        return order is null ? NotFound() : Ok(order);
    }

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
