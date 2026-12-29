using System.Security.Claims;
using MealPlanning.Domain.Services;
using MealPlanning.Models.DTOs.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MealPlanning.Api.Controllers;

[Route("api/user/[controller]")]
[ApiController]
[Authorize(Roles = "EMPLOYEE,CUSTOMER")]
public class FeedbackController : ControllerBase
{
    private readonly UserOrderService _orderService;

    public FeedbackController(UserOrderService orderService)
    {
        _orderService = orderService;
    }

    private int GetCurrentUserId() =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // POST /api/feedback (Picked Up ပြီးမှ Rating 1-5 & Comment ပေးရန်)
    [HttpPost]
    public async Task<IActionResult> SubmitFeedback([FromBody] CreateFeedbackRequestDto dto)
    {
        var result = await _orderService.SubmitFeedbackAsync(GetCurrentUserId(), dto);
        if (!result.Success)
            return BadRequest(new { message = result.Message });

        return Ok(new { message = result.Message });
    }
}