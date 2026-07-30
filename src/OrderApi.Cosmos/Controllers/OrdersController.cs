using Microsoft.AspNetCore.Mvc;
using OrderApi.Cosmos.DTOs;
using OrderApi.Cosmos.Services;

namespace OrderApi.Cosmos.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController(IOrderService orderService) : ControllerBase
{
    // FAST, single-partition read: both the order id and its partition key (customerId) are known.
    [HttpGet("{id}")]
    public async Task<ActionResult<OrderResponse>> GetById(
        string id, [FromQuery] Guid customerId, CancellationToken ct)
    {
        var order = await orderService.GetOrderAsync(id, customerId, ct);
        return order is null ? NotFound() : Ok(order);
    }

    // FAST, single-partition read: every order for one customer.
    [HttpGet("by-customer/{customerId:guid}")]
    public async Task<ActionResult<List<OrderResponse>>> GetByCustomer(Guid customerId, CancellationToken ct) =>
        Ok(await orderService.GetOrdersByCustomerAsync(customerId, ct));

    // SLOWER, cross-partition read: no customerId, so every partition has to be checked.
    [HttpGet("by-status/{status}")]
    public async Task<ActionResult<List<OrderResponse>>> GetByStatus(string status, CancellationToken ct) =>
        Ok(await orderService.GetOrdersByStatusAsync(status, ct));

    [HttpPost]
    public async Task<ActionResult<OrderResponse>> Create(CreateOrderRequest request, CancellationToken ct)
    {
        var created = await orderService.CreateOrderAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id, customerId = created.CustomerId }, created);
    }

    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateStatus(
        string id, [FromQuery] Guid customerId, UpdateOrderStatusRequest request, CancellationToken ct)
    {
        var updated = await orderService.UpdateStatusAsync(id, customerId, request.Status, ct);
        return updated ? NoContent() : NotFound();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id, [FromQuery] Guid customerId, CancellationToken ct)
    {
        var deleted = await orderService.DeleteOrderAsync(id, customerId, ct);
        return deleted ? NoContent() : NotFound();
    }
}
