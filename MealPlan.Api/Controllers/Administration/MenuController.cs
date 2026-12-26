using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCateenManagement.Domain.Menu;
using SmartCateenManagement.Model.Auth;
using SmartCateenManagement.Model.Menu;

namespace SmartCateenManagement.Api.Controllers;

[ApiController]
[Route("api/admin/[controller]")]
public class MenuController : ControllerBase
{
    private readonly IMenuService _menuService;

    public MenuController(IMenuService menuService)
    {
        _menuService = menuService;
    }

    [HttpPost]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<IActionResult> SaveMenu([FromBody] SaveDailyMenuRequest request)
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(claim, out var adminId)) return Unauthorized();

        var result = await _menuService.SaveMenuAsync(adminId, request);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPatch("{menuId:int}/publish")]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<IActionResult> PublishMenu(int menuId, [FromBody] PublishMenuRequest request)
    {
        var result = await _menuService.PublishMenuAsync(menuId, request.IsPublished);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpGet("daily")]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<IActionResult> GetDaily([FromQuery] DateOnly? date = null, [FromQuery] bool onlyPublished = false)
    {
        var targetDate = date ?? DateOnly.FromDateTime(MealPlan.Domain.BusinessClock.Today);
        var result = await _menuService.GetDailyMenusAsync(targetDate, onlyPublished);
        return Ok(result);
    }

    [HttpGet("upcoming")]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<IActionResult> GetUpcoming([FromQuery] DateOnly? fromDate = null, [FromQuery] bool onlyPublished = false)
    {
        var startDate = fromDate ?? DateOnly.FromDateTime(MealPlan.Domain.BusinessClock.Today);
        var result = await _menuService.GetUpcomingMenusAsync(startDate, onlyPublished);
        return Ok(result);
    }

    [HttpGet("{menuId:int}")]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<IActionResult> GetById(int menuId)
    {
        var result = await _menuService.GetMenuByIdAsync(menuId);
        return result.Success ? Ok(result) : NotFound(result);
    }
}
