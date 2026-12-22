using MealPlanning.Models.DTOs.User;
using MealPlanning.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace MealPlanning.Web.Controllers;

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

        var (success, orders, error) = await _api.GetAsync<List<OrderResponseDto>>("api/userorders/my-orders");
        if (!success)
        {
            TempData["Error"] = error;
            return View(new List<OrderResponseDto>());
        }

        return View(orders ?? new List<OrderResponseDto>());
    }

    // GET /Order/QrTicket/{id} — တကယ့် QR Code ပုံကြီး ပြသရန်
    [HttpGet]
    public async Task<IActionResult> QrTicket(int id)
    {
        if (string.IsNullOrEmpty(HttpContext.Session.GetString("JwtToken")))
            return RedirectToAction("Login", "Auth");

        var (success, order, error) = await _api.GetAsync<OrderResponseDto>($"api/userorders/{id}/qr");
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

        var (success, message) = await _api.DeleteAsync($"api/userorders/{id}");
        TempData[success ? "Success" : "Error"] = message;
        return RedirectToAction("MyOrders");
    }

    // POST /Order/SubmitFeedback — Picked Up ပြီးမှ Star Rating (1-5) & Comment ပေး
    [HttpPost]
    public async Task<IActionResult> SubmitFeedback(CreateFeedbackRequestDto dto)
    {
        if (string.IsNullOrEmpty(HttpContext.Session.GetString("JwtToken")))
            return RedirectToAction("Login", "Auth");

        var (success, _, message) = await _api.PostAsync<CreateFeedbackRequestDto, object>("api/feedback", dto);
        TempData[success ? "Success" : "Error"] = message;
        return RedirectToAction("MyOrders");
    }
}