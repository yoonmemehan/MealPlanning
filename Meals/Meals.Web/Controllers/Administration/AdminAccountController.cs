using Microsoft.AspNetCore.Mvc;
using SmartCateenManagement.Model.Admin;
using SmartCateenManagement.Model.Auth;
using SmartCateenManagement.Model.Common;
using SmartCateenManagement.Web.Services;

namespace SmartCateenManagement.Web.Controllers;

[Microsoft.AspNetCore.Authorization.Authorize(Roles = "ADMIN")]
public class AdminAccountController : Controller
{
    private readonly ApiClient _api;

    public AdminAccountController(ApiClient api)
    {
        _api = api;
    }

    public async Task<IActionResult> Index(string? role = null)
    {
        if (string.IsNullOrEmpty(HttpContext.Session.GetString("JwtToken")))
            return RedirectToAction("Login", "AdminAuth");

        var url = string.IsNullOrWhiteSpace(role) ? "api/admin/account/users" : $"api/admin/account/users?role={role}";
        var res = await _api.GetAsync<ApiResponse<List<UserProfileDto>>>(url);
        ViewBag.SelectedRole = role;
        return View(res?.Data ?? new List<UserProfileDto>());
    }

    [HttpPost]
    public async Task<IActionResult> CreateEmployee(CreateEmployeeRequest model)
    {
        var res = await _api.PostAsync<ApiResponse<UserProfileDto>>("api/admin/account/employee", model);
        TempData[res?.Success == true ? "Success" : "Error"] = res?.Message ?? "Error creating employee.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> CreateKitchen(CreateKitchenRequest model)
    {
        var res = await _api.PostAsync<ApiResponse<UserProfileDto>>("api/admin/account/kitchen", model);
        TempData[res?.Success == true ? "Success" : "Error"] = res?.Message ?? "Error creating kitchen account.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> ToggleStatus(int userId, bool isActive)
    {
        var res = await _api.PatchAsync<ApiResponse<UserProfileDto>>(
            $"api/admin/account/{userId}/status",
            new ToggleAccountStatusRequest { IsActive = isActive });

        TempData[res?.Success == true ? "Success" : "Error"] = res?.Message ?? "Error updating status.";
        return RedirectToAction(nameof(Index));
    }
}
