using System.Security.Claims;
using MealPlanning.Domain.Services;
using MealPlanning.Models.DTOs.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MealPlanning.Api.Controllers;

[Route("api/user/[controller]")]
[ApiController]
[Authorize(Roles = "EMPLOYEE,CUSTOMER")]
public class UserOrdersController : ControllerBase
{
    private readonly UserOrderService _orderService;

    public UserOrdersController(UserOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpGet("my-orders")]
    public async Task<IActionResult> GetMyOrders()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdClaim, out var userId)) return Unauthorized();
        var orders = await _orderService.GetMyOrdersAsync(userId);
        return Ok(orders);
    }

    [HttpGet("{id}/qr")]
    public async Task<IActionResult> GetOrderQr(int id)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdClaim, out var userId)) return Unauthorized();
        var order = await _orderService.GetOrderQrAsync(userId, id);
        if (order == null) return NotFound(new { message = "Order not found." });
        return Ok(order);
    }

    [HttpPost]
    public async Task<IActionResult> PlaceOrder([FromBody] CreateOrderRequestDto dto)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var role = User.FindFirstValue(ClaimTypes.Role) ?? "CUSTOMER";
        if (!int.TryParse(userIdClaim, out var userId)) return Unauthorized();
        var (success, message, order) = await _orderService.CreateOrderAsync(userId, role, dto);
        if (!success) return BadRequest(new { message });
        return Ok(new { message, data = order });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateOrder(int id, [FromBody] UpdateOrderRequestDto dto)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var role = User.FindFirstValue(ClaimTypes.Role) ?? "CUSTOMER";
        if (!int.TryParse(userIdClaim, out var userId)) return Unauthorized();
        var (success, message, order) = await _orderService.UpdateOrderAsync(userId, role, id, dto);
        if (!success) return BadRequest(new { message });
        return Ok(new { message, data = order });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> CancelOrder(int id)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdClaim, out var userId)) return Unauthorized();
        var (success, message) = await _orderService.CancelOrderAsync(userId, id);
        if (!success) return BadRequest(new { message });
        return Ok(new { message });
    }

    [HttpGet("points")]
    public async Task<IActionResult> GetAvailablePoints()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdClaim, out var userId)) return Unauthorized();
        var points = await _orderService.GetAvailablePointsAsync(userId);
        return Ok(new { points });
    }

    [HttpGet("wallet-balance")]
    public async Task<IActionResult> GetWalletBalance()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdClaim, out var userId)) return Unauthorized();
        var balance = await _orderService.GetWalletBalanceAsync(userId);
        return Ok(new { balance });
    }

    [HttpPost("wallet-topup")]
    public async Task<IActionResult> TopUpWallet([FromBody] TopUpWalletRequestDto dto)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdClaim, out var userId)) return Unauthorized();
        var (success, message, newBalance) = await _orderService.TopUpWalletAsync(userId, dto.Amount, dto.Method ?? "KPAY");
        if (!success) return BadRequest(new { message });
        return Ok(new { message, balance = newBalance });
    }
}

public class TopUpWalletRequestDto
{
    public decimal Amount { get; set; }
    public string? Method { get; set; }
}
