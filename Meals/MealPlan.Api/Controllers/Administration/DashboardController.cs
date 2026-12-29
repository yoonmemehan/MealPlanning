using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCateenManagement.Domain.Admin;
using SmartCateenManagement.Model.Auth;

namespace SmartCateenManagement.Api.Controllers;

[ApiController]
[Route("api/admin/[controller]")]
[Authorize(Roles = UserRoles.Admin)]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet]
    public async Task<IActionResult> GetDashboard([FromQuery] int trendDays = 14)
    {
        var result = await _dashboardService.GetDashboardAsync(trendDays);
        return Ok(result);
    }

    [HttpGet("feedbacks")]
    public async Task<IActionResult> GetFeedbacks()
    {
        var result = await _dashboardService.GetFeedbacksAsync();
        return Ok(result);
    }
}
