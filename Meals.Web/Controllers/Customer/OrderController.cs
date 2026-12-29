using MealPlanning.Models.DTOs.User;
using MealPlanning.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace MealPlanning.Web.Controllers;

[Microsoft.AspNetCore.Authorization.Authorize(Roles = "EMPLOYEE,CUSTOMER")]
public class OrderController : Controller
{
    private readonly ApiClientService _api;

    public OrderController(ApiClientService api)
    {
        _api = api;
    }

    // GET /Order/MyOrders — Meal Order History + Rating
    [HttpGet]
    public async Task<IActionResult> MyOrders()
    {
        if (string.IsNullOrEmpty(HttpContext.Session.GetString("JwtToken")))
            return RedirectToAction("Login", "Auth");

        var (success, orders, error) = await _api.GetAsync<List<OrderResponseDto>>("api/user/userorders/my-orders");
        if (!success)
        {
            TempData["Error"] = error;
            return View(new List<OrderResponseDto>());
        }

        var (balOk, balData, _) = await _api.GetAsync<WalletBalanceDto>("api/user/userorders/wallet-balance");
        ViewBag.WalletBalance = balOk && balData != null ? balData.Balance : 0m;

        return View(orders ?? new List<OrderResponseDto>());
    }

    // GET /Order/QrTicket/{id} — တကယ့် QR Code ပုံကြီး ပြသရန်
    [HttpGet]
    public async Task<IActionResult> QrTicket(int id)
    {
        if (string.IsNullOrEmpty(HttpContext.Session.GetString("JwtToken")))
            return RedirectToAction("Login", "Auth");

        var (success, order, error) = await _api.GetAsync<OrderResponseDto>($"api/user/userorders/{id}/qr");
        if (!success || order == null)
        {
            TempData["Error"] = error;
            return RedirectToAction("MyOrders");
        }

        return View(order);
    }

    // POST /Order/Cancel — Cutoff Time မတိုင်မီ Order Cancel
    [HttpPost]
    public async Task<IActionResult> Cancel(int id)
    {
        if (string.IsNullOrEmpty(HttpContext.Session.GetString("JwtToken")))
            return RedirectToAction("Login", "Auth");

        var (success, message) = await _api.DeleteAsync($"api/user/userorders/{id}");
        TempData[success ? "Success" : "Error"] = message;
        return RedirectToAction("MyOrders");
    }

    [HttpPost]
    public async Task<IActionResult> TopUpWallet(decimal amount, string method)
    {
        if (string.IsNullOrEmpty(HttpContext.Session.GetString("JwtToken")))
            return RedirectToAction("Login", "Auth");

        var (success, res, message) = await _api.PostAsync<object, WalletTopUpResponseDto>("api/user/userorders/wallet-topup", new { amount, method });
        if (success && res != null)
            TempData["Success"] = res.Message ?? $"Topped up {amount:N0} MMK via {method}.";
        else
            TempData["Error"] = string.IsNullOrWhiteSpace(message) ? "Top-up failed." : message;

        return RedirectToAction("MyOrders", new { tab = "wallet" });
    }

    public class WalletBalanceDto { public decimal Balance { get; set; } }
    public class WalletTopUpResponseDto { public string? Message { get; set; } public decimal Balance { get; set; } }

    // POST /Order/SubmitFeedback — Picked Up ပြီးမှ Star Rating (1-5) & Comment ပေး
    [HttpPost]
    public async Task<IActionResult> SubmitFeedback(CreateFeedbackRequestDto dto)
    {
        if (string.IsNullOrEmpty(HttpContext.Session.GetString("JwtToken")))
            return RedirectToAction("Login", "Auth");

        var (success, _, message) = await _api.PostAsync<CreateFeedbackRequestDto, object>("api/user/feedback", dto);
        TempData[success ? "Success" : "Error"] = message;
        return RedirectToAction("MyOrders");
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var (success, order, error) = await _api.GetAsync<OrderResponseDto>($"api/user/userorders/{id}/qr");
        if (!success || order is null || !order.CanModify) { TempData["Error"] = "This order cannot be edited."; return RedirectToAction(nameof(MyOrders)); }
        var (_, menus, _) = await _api.GetAsync<List<DailyMenuRecommendationResponseDto>>("api/user/usermenus/upcoming");
        var menu = menus?.FirstOrDefault(m => m.MenuId == order.MenuId);
        if (menu is null) { TempData["Error"] = "The menu is no longer available."; return RedirectToAction(nameof(MyOrders)); }
        return View(new Meals.Web.Models.EditOrderViewModel(order, menu));
    }
    [HttpPost]
    public async Task<IActionResult> Edit(int id, UpdateOrderRequestDto request)
    {
        if (!ModelState.IsValid) { TempData["Error"] = "Check your order details."; return RedirectToAction(nameof(Edit), new { id }); }
        var (success, message) = await _api.PutAsync($"api/user/userorders/{id}", request);
        TempData[success ? "Success" : "Error"] = message;
        return RedirectToAction(nameof(MyOrders));
    }
}