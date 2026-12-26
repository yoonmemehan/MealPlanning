using System.Security.Claims;
using MealPlanning.Domain.Services;
using MealPlanning.Models.DTOs.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace MealPlan.Api.Controllers;
[ApiController, Route("api/orders"), Authorize(Roles = "EMPLOYEE,CUSTOMER")]
public sealed class OrdersController(UserOrderService orders) : ControllerBase
{
    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private string Role => User.FindFirstValue(ClaimTypes.Role)!;
    public sealed record FeedbackRequest(byte Rating, string? Comment);
    [HttpPost] public async Task<IActionResult> Create(CreateOrderRequestDto request) {
        var result = await orders.CreateOrderAsync(UserId, Role, request);
        return result.Success ? Ok(result.Order) : BadRequest(new { message = result.Message });
    }
    [HttpPut("{orderId:int}")] public async Task<IActionResult> Update(int orderId, UpdateOrderRequestDto request) {
        var result = await orders.UpdateOrderAsync(UserId, Role, orderId, request);
        return result.Success ? Ok(result.Order) : BadRequest(new { message = result.Message });
    }
    [HttpDelete("{orderId:int}")] public async Task<IActionResult> Cancel(int orderId) {
        var result = await orders.CancelOrderAsync(UserId, orderId);
        return result.Success ? Ok(new { message = result.Message }) : BadRequest(new { message = result.Message });
    }
    [HttpGet("my-history")] public async Task<IActionResult> History() => Ok(await orders.GetMyOrdersAsync(UserId));
    [HttpPost("{orderId:int}/feedback")] public async Task<IActionResult> Feedback(int orderId, CreateFeedbackRequestDto request) {
        request.OrderId = orderId;
        var result = await orders.SubmitFeedbackAsync(UserId, request);
        return result.Success ? Ok(new { message = result.Message }) : BadRequest(new { message = result.Message });
    }
}
