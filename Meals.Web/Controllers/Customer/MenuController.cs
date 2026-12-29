using MealPlanning.Models.DTOs.User;
using MealPlanning.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace MealPlanning.Web.Controllers;

[Microsoft.AspNetCore.Authorization.Authorize(Roles = "EMPLOYEE,CUSTOMER")]
public class MenuController : Controller
{
    private readonly ApiClientService _api;

    public MenuController(ApiClientService api)
    {
        _api = api;
    }

    // GET /Menu — Published Upcoming Menus + Smart Recommendation (🔴🟡🟢)
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        if (string.IsNullOrEmpty(HttpContext.Session.GetString("JwtToken")))
            return RedirectToAction("Login", "Auth");

        var (success, menus, error) = await _api.GetAsync<List<DailyMenuRecommendationResponseDto>>("api/user/usermenus/upcoming");
        if (!success)
        {
            TempData["Error"] = error;
            return View(new List<DailyMenuRecommendationResponseDto>());
        }

        var (ptsOk, ptsData, _) = await _api.GetAsync<PointsDto>("api/user/userorders/points");
        ViewBag.AvailablePoints = ptsOk && ptsData != null ? ptsData.Points : 0;

        return View(menus ?? new List<DailyMenuRecommendationResponseDto>());
    }

    public class PointsDto { public int Points { get; set; } }

    // POST /Menu/PlaceOrder — Order (Main / Substitute) သို့မဟုတ် Skip Meal
    [HttpPost]
    public async Task<IActionResult> PlaceOrder(CreateOrderRequestDto dto)
    {
        if (string.IsNullOrEmpty(HttpContext.Session.GetString("JwtToken")))
            return RedirectToAction("Login", "Auth");

        var (success, result, message) = await _api.PostAsync<CreateOrderRequestDto, OrderWrapResponse>("api/user/userorders", dto);
        if (!success || result?.Data == null)
        {
            TempData["Error"] = message;
            return RedirectToAction("Index");
        }

        TempData["Success"] = message;

        // Skip Meal ဖြစ်လျှင် Order History သို့၊ Order တင်လျှင် QR Code Ticket သို့ တန်းပို့မည်
        if (result.Data.OrderStatus == "SKIPPED")
            return RedirectToAction("MyOrders", "Order");

        return RedirectToAction("QrTicket", "Order", new { id = result.Data.OrderId });
    }

    private class OrderWrapResponse
    {
        public string Message { get; set; } = string.Empty;
        public OrderResponseDto? Data { get; set; }
    }
}