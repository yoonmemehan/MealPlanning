using Microsoft.AspNetCore.Mvc;
using SmartCateenManagement.Model.Common;
using SmartCateenManagement.Model.Kitchen;
using SmartCateenManagement.Web.Services;

namespace SmartCateenManagement.Web.Controllers;

[Microsoft.AspNetCore.Authorization.Authorize(Roles = "ADMIN,KITCHEN")]
public class KitchenPanelController : Controller
{
    private readonly ApiClient _api;

    public KitchenPanelController(ApiClient api)
    {
        _api = api;
    }

    public async Task<IActionResult> Summary(DateOnly? date = null, string? mealType = null)
    {
        if (string.IsNullOrEmpty(HttpContext.Session.GetString("JwtToken")))
            return RedirectToAction("Login", "AdminAuth");

        var targetDate = date ?? DateOnly.FromDateTime(MealPlan.Domain.BusinessClock.Today);
        var url = $"api/admin/kitchen/cooking-summary?date={targetDate:yyyy-MM-dd}";
        if (!string.IsNullOrWhiteSpace(mealType))
            url += $"&mealType={mealType}";

        var res = await _api.GetAsync<ApiResponse<DailyCookingSummaryDto>>(url);
        ViewBag.TargetDate = targetDate;
        ViewBag.MealType = mealType;
        return View(res?.Data ?? new DailyCookingSummaryDto { Date = targetDate });
    }

    public async Task<IActionResult> ExportCsv(DateOnly? date = null, string? mealType = null, string? customerRole = null)
    {
        var targetDate = date ?? DateOnly.FromDateTime(MealPlan.Domain.BusinessClock.Today);
        var url = $"api/admin/kitchen/cooking-summary/export/csv?date={targetDate:yyyy-MM-dd}&mealType={mealType}&customerRole={customerRole}";
        var bytes = await _api.GetBytesAsync(url);
        return File(bytes, "text/csv; charset=utf-8", $"cooking-summary-{targetDate:yyyyMMdd}.csv");
    }

    public async Task<IActionResult> ExportExcel(DateOnly? date = null, string? mealType = null, string? customerRole = null)
    {
        var targetDate = date ?? DateOnly.FromDateTime(MealPlan.Domain.BusinessClock.Today);
        var url = $"api/admin/kitchen/cooking-summary/export/excel?date={targetDate:yyyy-MM-dd}&mealType={mealType}&customerRole={customerRole}";
        var bytes = await _api.GetBytesAsync(url);
        return File(bytes, "application/vnd.ms-excel", $"cooking-summary-{targetDate:yyyyMMdd}.xls");
    }

    [HttpGet]
    public IActionResult Checkin()
    {
        if (string.IsNullOrEmpty(HttpContext.Session.GetString("JwtToken")))
            return RedirectToAction("Login", "AdminAuth");

        return View();
    }

    [HttpPost]
    public async Task<IActionResult> VerifyQr(QrVerifyRequest model)
    {
        var res = await _api.PostAsync<ApiResponse<QrCheckinResponse>>("api/admin/kitchen/qr/verify", model);
        if (res is null || !res.Success)
            ViewBag.Error = string.IsNullOrWhiteSpace(res?.Message) ? "Verification failed. Please sign in again or check the code." : res.Message;
        else
            ViewBag.Success = res.Message;

        return View("Checkin", res?.Data);
    }

    [HttpPost]
    public async Task<IActionResult> ConfirmPayment(ConfirmPaymentPickupRequest model)
    {
        var res = await _api.PostAsync<ApiResponse<QrCheckinResponse>>("api/admin/kitchen/qr/confirm-payment", model);
        if (res is null || !res.Success)
            ViewBag.Error = res?.Message ?? "Payment confirmation failed.";
        else
            ViewBag.Success = res.Message;

        return View("Checkin", res?.Data);
    }

    [HttpGet]
    public async Task<IActionResult> PaymentHistory()
    {
        var res = await _api.GetAsync<ApiResponse<List<QrCheckinResponse>>>("api/admin/kitchen/payments");
        return View(res?.Data ?? new List<QrCheckinResponse>());
    }
}
