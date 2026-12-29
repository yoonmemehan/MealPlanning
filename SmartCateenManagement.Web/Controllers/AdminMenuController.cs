using Microsoft.AspNetCore.Mvc;
using SmartCateenManagement.Model.Common;
using SmartCateenManagement.Model.Food;
using SmartCateenManagement.Model.Menu;
using SmartCateenManagement.Web.Services;

namespace SmartCateenManagement.Web.Controllers;

public class AdminMenuController : Controller
{
    private readonly ApiClient _api;

    public AdminMenuController(ApiClient api)
    {
        _api = api;
    }

    public async Task<IActionResult> Index(DateOnly? date = null)
    {
        if (string.IsNullOrEmpty(HttpContext.Session.GetString("JwtToken")))
            return RedirectToAction("Login", "AdminAuth");

        var targetDate = date ?? DateOnly.FromDateTime(DateTime.Today);
        var dailyRes = await _api.GetAsync<ApiResponse<List<DailyMenuDto>>>($"api/menu/daily?date={targetDate:yyyy-MM-dd}");
        var upcomingRes = await _api.GetAsync<ApiResponse<List<DailyMenuDto>>>($"api/menu/upcoming?fromDate={targetDate:yyyy-MM-dd}");
        var foodsRes = await _api.GetAsync<ApiResponse<List<FoodDto>>>("api/food?isActive=true");

        ViewBag.TargetDate = targetDate;
        ViewBag.UpcomingMenus = upcomingRes?.Data ?? new List<DailyMenuDto>();
        ViewBag.Foods = foodsRes?.Data ?? new List<FoodDto>();

        return View(dailyRes?.Data ?? new List<DailyMenuDto>());
    }

    [HttpPost]
    public async Task<IActionResult> Save(SaveDailyMenuRequest? model)
    {
        if (model is null)
        {
            TempData["Error"] = "Invalid menu form data.";
            return RedirectToAction(nameof(Index));
        }

        var res = await _api.PostAsync<ApiResponse<DailyMenuDto>>("api/menu", model);
        TempData[res?.Success == true ? "Success" : "Error"] = res?.Message ?? "Error saving menu.";
        return RedirectToAction(nameof(Index), new { date = model.MenuDate.ToString("yyyy-MM-dd") });
    }

    [HttpPost]
    public async Task<IActionResult> Publish(int menuId, bool isPublished)
    {
        var res = await _api.PatchAsync<ApiResponse<DailyMenuDto>>(
            $"api/menu/{menuId}/publish",
            new PublishMenuRequest { IsPublished = isPublished });

        TempData[res?.Success == true ? "Success" : "Error"] = res?.Message ?? "Error updating publish status.";
        return RedirectToAction(nameof(Index));
    }
}
