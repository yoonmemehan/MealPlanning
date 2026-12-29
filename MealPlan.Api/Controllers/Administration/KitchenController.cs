using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCateenManagement.Domain.Kitchen;
using SmartCateenManagement.Model.Auth;
using SmartCateenManagement.Model.Kitchen;

namespace SmartCateenManagement.Api.Controllers;

[ApiController]
[Route("api/admin/[controller]")]
[Authorize(Roles = $"{UserRoles.Admin},{UserRoles.Kitchen}")]
public class KitchenController : ControllerBase
{
    private readonly IKitchenService _kitchenService;
    private readonly IQrCheckinService _qrCheckinService;

    public KitchenController(IKitchenService kitchenService, IQrCheckinService qrCheckinService)
    {
        _kitchenService = kitchenService;
        _qrCheckinService = qrCheckinService;
    }

    [HttpGet("cooking-summary")]
    public async Task<IActionResult> GetCookingSummary([FromQuery] DateOnly? date = null, [FromQuery] string? mealType = null)
    {
        var targetDate = date ?? DateOnly.FromDateTime(MealPlan.Domain.BusinessClock.Today);
        var result = await _kitchenService.GetDailyCookingSummaryAsync(targetDate, mealType);
        return Ok(result);
    }

    [HttpGet("cooking-summary/export/csv")]
    public async Task<IActionResult> ExportCsv(
        [FromQuery] DateOnly? date = null,
        [FromQuery] string? mealType = null,
        [FromQuery] string? customerRole = null)
    {
        var targetDate = date ?? DateOnly.FromDateTime(MealPlan.Domain.BusinessClock.Today);
        var bytes = await _kitchenService.ExportDailySummaryCsvAsync(targetDate, mealType, customerRole);
        var fileName = $"cooking-summary-{targetDate:yyyyMMdd}.csv";
        return File(bytes, "text/csv; charset=utf-8", fileName);
    }

    [HttpGet("cooking-summary/export/excel")]
    public async Task<IActionResult> ExportExcel(
        [FromQuery] DateOnly? date = null,
        [FromQuery] string? mealType = null,
        [FromQuery] string? customerRole = null)
    {
        var targetDate = date ?? DateOnly.FromDateTime(MealPlan.Domain.BusinessClock.Today);
        var bytes = await _kitchenService.ExportDailySummaryExcelAsync(targetDate, mealType, customerRole);
        var fileName = $"cooking-summary-{targetDate:yyyyMMdd}.xls";
        return File(bytes, "application/vnd.ms-excel", fileName);
    }

    [HttpPost("qr/verify")]
    public async Task<IActionResult> VerifyQr([FromBody] QrVerifyRequest request)
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(claim, out var staffId)) return Unauthorized();

        var result = await _qrCheckinService.VerifyAndCheckinAsync(staffId, request);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPost("qr/confirm-payment")]
    public async Task<IActionResult> ConfirmPaymentAndPickup([FromBody] ConfirmPaymentPickupRequest request)
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(claim, out var staffId)) return Unauthorized();

        var result = await _qrCheckinService.ConfirmPaymentAndPickupAsync(staffId, request);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpGet("payments")]
    public async Task<IActionResult> GetPaymentHistory()
    {
        var result = await _qrCheckinService.GetPaymentHistoryAsync();
        return Ok(result);
    }
}
