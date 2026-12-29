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

    private int GetCurrentUserId() =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private string GetCurrentUserRole() =>
        User.FindFirstValue(ClaimTypes.Role) ?? "CUSTOMER";

    // POST /api/userorders (Order တင် / Skip Meal)
    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequestDto dto)
    {
        var result = await _orderService.CreateOrderAsync(GetCurrentUserId(), GetCurrentUserRole(), dto);
        if (!result.Success)
            return BadRequest(new { message = result.Message });

        return Ok(new { message = result.Message, data = result.Order });
    }

    // PUT /api/userorders/{orderId} (Cutoff မတိုင်မီ ပြင်ဆင်)
    [HttpPut("{orderId:int}")]
    public async Task<IActionResult> UpdateOrder(int orderId, [FromBody] UpdateOrderRequestDto dto)
    {
        var result = await _orderService.UpdateOrderAsync(GetCurrentUserId(), GetCurrentUserRole(), orderId, dto);
        if (!result.Success)
            return BadRequest(new { message = result.Message });

        return Ok(new { message = result.Message, data = result.Order });
    }

    // DELETE /api/userorders/{orderId} (Cutoff မတိုင်မီ Cancel)
    [HttpDelete("{orderId:int}")]
    public async Task<IActionResult> CancelOrder(int orderId)
    {
        var result = await _orderService.CancelOrderAsync(GetCurrentUserId(), orderId);
        if (!result.Success)
            return BadRequest(new { message = result.Message });

        return Ok(new { message = result.Message });
    }

    // GET /api/userorders/my-orders (Order History)
    [HttpGet("my-orders")]
    public async Task<IActionResult> GetMyOrders()
    {
        var orders = await _orderService.GetMyOrdersAsync(GetCurrentUserId());
        return Ok(orders);
    }

    // GET /api/userorders/{orderId}/qr (QR Ticket ကြည့်ရန်)
    [HttpGet("{orderId:int}/qr")]
    public async Task<IActionResult> GetOrderQr(int orderId)
    {
        var order = await _orderService.GetOrderQrAsync(GetCurrentUserId(), orderId);
        if (order == null) return NotFound(new { message = "Order မတွေ့ပါ။" });
        return Ok(order);
    }
}