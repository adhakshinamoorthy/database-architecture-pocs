using Microsoft.AspNetCore.Mvc;
using OrderApi.MySql.DTOs;
using OrderApi.MySql.Services;

namespace OrderApi.MySql.Controllers;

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

    // DB-specific demo endpoint: GET /api/orders/search?term=fragile
    // Full orders whose Notes match the search term, via MySQL's FULLTEXT index.
    [HttpGet("search")]
    public async Task<ActionResult<List<OrderResponse>>> SearchByNotes(
        [FromQuery] string term, CancellationToken ct) =>
        Ok(await orderService.SearchByNotesAsync(term, ct));

    // DB-specific demo endpoint: GET /api/orders/search/ranked?term=fragile
    // Same search, but returns MySQL's own relevance score for each match.
    [HttpGet("search/ranked")]
    public async Task<ActionResult<List<NotesSearchResultResponse>>> SearchByNotesRanked(
        [FromQuery] string term, CancellationToken ct) =>
        Ok(await orderService.SearchByNotesRankedAsync(term, ct));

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
