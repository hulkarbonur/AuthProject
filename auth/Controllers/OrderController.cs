using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Application.DTOs;
using Application.Services;
using System.Security.Claims;

namespace auth.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrderController : ControllerBase
{
    private readonly OrderService _orderService;

    public OrderController(OrderService orderService)
    {
        _orderService = orderService;
    }
    
    [HttpPost]
    [Authorize(Roles = "User")]
    public async Task<IActionResult> Create(OrderDto dto)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var order = await _orderService.CreateAsync(userId, dto);
        return Ok(order);
    }

    // USER → READ own orders
    [HttpGet]
    [Authorize(Roles = "User")]
    public async Task<IActionResult> MyOrders()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var orders = await _orderService.GetUserOrders(userId);
        return Ok(orders);
    }

    // USER → UPDATE
    [HttpPut("{id}")]
    [Authorize(Roles = "User")]
    public async Task<IActionResult> Update(int id, OrderDto dto)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var updated = await _orderService.UpdateAsync(userId, id, dto);
        if (updated == null) return NotFound();

        return Ok(updated);
    }

    // USER → DELETE
    [HttpDelete("{id}")]
    [Authorize(Roles = "User")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var deleted = await _orderService.DeleteAsync(userId, id);
        if (!deleted) return NotFound();

        return NoContent();
    }
    
    [HttpPatch("cancel/{id}")]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Cancel(int id)
    {
        var cancelled = await _orderService.CancelAsync(id);
        if (!cancelled) return NotFound();

        return Ok("Order cancelled");
    }
}
