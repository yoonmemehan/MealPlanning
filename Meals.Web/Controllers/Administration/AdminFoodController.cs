using Microsoft.AspNetCore.Mvc;
using SmartCateenManagement.Model.Common;
using SmartCateenManagement.Model.Food;
using SmartCateenManagement.Web.Services;

namespace SmartCateenManagement.Web.Controllers;

[Microsoft.AspNetCore.Authorization.Authorize(Roles = "ADMIN")]
public class AdminFoodController : Controller
{
    private readonly ApiClient _api;
    private readonly IWebHostEnvironment _env;

    public AdminFoodController(ApiClient api, IWebHostEnvironment env)
    {
        _api = api;
        _env = env;
    }

    public async Task<IActionResult> Index(string? category = null)
    {
        if (string.IsNullOrEmpty(HttpContext.Session.GetString("JwtToken")))
            return RedirectToAction("Login", "AdminAuth");

        var url = string.IsNullOrWhiteSpace(category) ? "api/admin/food" : $"api/admin/food?category={category}";
        var res = await _api.GetAsync<ApiResponse<List<FoodDto>>>(url);
        ViewBag.SelectedCategory = category;
        return View(res?.Data ?? new List<FoodDto>());
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateFoodRequest model, IFormFile? ImageFile)
    {
        if (ImageFile is { Length: > 0 })
        {
            var extension = Path.GetExtension(ImageFile.FileName).ToLowerInvariant();
            if (ImageFile.Length > 5 * 1024 * 1024 || !new[] { ".jpg", ".jpeg", ".png", ".webp" }.Contains(extension))
            {
                TempData["Error"] = "Choose a JPG, PNG, or WebP image smaller than 5 MB.";
                return RedirectToAction(nameof(Index));
            }
            var folder = Path.Combine(_env.WebRootPath, "images", "foods");
            Directory.CreateDirectory(folder);
            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(ImageFile.FileName)}";
            var filePath = Path.Combine(folder, fileName);
            await using var stream = new FileStream(filePath, FileMode.Create);
            await ImageFile.CopyToAsync(stream);
            model.ImageUrl = $"/images/foods/{fileName}";
        }

        var res = await _api.PostAsync<ApiResponse<FoodDto>>("api/admin/food", model);
        TempData[res?.Success == true ? "Success" : "Error"] = res?.Message ?? "Error adding food.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> ToggleStatus(int foodId, bool isActive)
    {
        var res = await _api.PatchAsync<ApiResponse<FoodDto>>(
            $"api/admin/food/{foodId}/status",
            new ToggleFoodStatusRequest { IsActive = isActive });

        TempData[res?.Success == true ? "Success" : "Error"] = res?.Message ?? "Error updating food status.";
        return RedirectToAction(nameof(Index));
    }
}
