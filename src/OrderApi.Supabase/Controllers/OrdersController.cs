using Microsoft.AspNetCore.Mvc;
using OrderApi.Supabase.DTOs;
using OrderApi.Supabase.Services;

namespace OrderApi.Supabase.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController(IOrderService orderService) : ControllerBase
{
    // FAST/SCOPED: only ever returns orders belonging to customerId - enforced by
    // Postgres itself via the RLS policy, not by a WHERE clause we wrote.
    [HttpGet]
    public async Task<ActionResult<List<OrderResponse>>> GetByCustomer(
        [FromQuery] Guid customerId, CancellationToken ct) =>
        Ok(await orderService.GetOrdersForCustomerAsync(customerId, ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<OrderResponse>> GetById(
        Guid id, [FromQuery] Guid customerId, CancellationToken ct)
    {
        var order = await orderService.GetOrderAsync(id, customerId, ct);
        return order is null ? NotFound() : Ok(order);
    }

    // DB-specific demo endpoint: GET /api/orders/without-rls-context
    // No customerId at all. With RLS enabled and no permissive default, this returns an
    // empty list even if rows exist - "default deny" made visible over HTTP.
    [HttpGet("without-rls-context")]
    public async Task<ActionResult<List<OrderResponse>>> GetWithoutRlsContext(CancellationToken ct) =>
        Ok(await orderService.GetOrdersWithoutRlsContextAsync(ct));

    [HttpPost]
    public async Task<ActionResult<OrderResponse>> Create(CreateOrderRequest request, CancellationToken ct)
    {
        var created = await orderService.CreateOrderAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id, customerId = created.CustomerId }, created);
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> UpdateStatus(
        Guid id, [FromQuery] Guid customerId, UpdateOrderStatusRequest request, CancellationToken ct)
    {
        var updated = await orderService.UpdateStatusAsync(id, customerId, request.Status, ct);
        return updated ? NoContent() : NotFound();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, [FromQuery] Guid customerId, CancellationToken ct)
    {
        var deleted = await orderService.DeleteOrderAsync(id, customerId, ct);
        return deleted ? NoContent() : NotFound();
    }
}
