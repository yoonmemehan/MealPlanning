using System.Security.Claims;
using MealPlanning.Domain.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MealPlanning.Api.Controllers;

[Route("api/user/[controller]")]
[ApiController]
[Authorize]
public class UserMenusController : ControllerBase
{
    private readonly RecommendationService _recommendationService;

    public UserMenusController(RecommendationService recommendationService)
    {
        _recommendationService = recommendationService;
    }

    private int GetCurrentUserId() =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private string GetCurrentUserRole() =>
        User.FindFirstValue(ClaimTypes.Role) ?? "CUSTOMER";

    // GET /api/usermenus/upcoming (ယနေ့နှင့် နောက်ရက်များ၏ Published Menu အားလုံး)
    [HttpGet("upcoming")]
    public async Task<IActionResult> GetUpcomingMenus()
    {
        var menus = await _recommendationService.GetUpcomingMenusAsync(GetCurrentUserId(), GetCurrentUserRole());
        return Ok(menus);
    }

    // GET /api/usermenus?mealType=LUNCH (Date မထည့်ရင် ယနေ့ရက်စွဲ ယူမည်)
    [HttpGet]
    public async Task<IActionResult> GetDailyMenu([FromQuery] DateOnly? date, [FromQuery] string mealType = "LUNCH")
    {
        var targetDate = date ?? DateOnly.FromDateTime(MealPlan.Domain.BusinessClock.Today);
        var menu = await _recommendationService.GetDailyMenuWithRecommendationsAsync(
            GetCurrentUserId(), GetCurrentUserRole(), targetDate, mealType);

        if (menu == null)
            return NotFound(new { message = $"{targetDate} ({mealType}) အတွက် Menu မထုတ်ပြန်ရသေးပါ။" });

        return Ok(menu);
    }
}