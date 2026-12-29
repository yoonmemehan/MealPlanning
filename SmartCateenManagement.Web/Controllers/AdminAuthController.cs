using Microsoft.AspNetCore.Mvc;
using SmartCateenManagement.Model.Auth;
using SmartCateenManagement.Model.Common;
using SmartCateenManagement.Web.Services;

namespace SmartCateenManagement.Web.Controllers;

public class AdminAuthController : Controller
{
    private readonly ApiClient _api;

    public AdminAuthController(ApiClient api)
    {
        _api = api;
    }

    [HttpGet]
    public IActionResult Login()
    {
        if (!string.IsNullOrEmpty(HttpContext.Session.GetString("JwtToken")))
            return RedirectToAction("Index", "AdminDashboard");

        return View(new LoginRequest());
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginRequest model)
    {
        if (!ModelState.IsValid) return View(model);

        var res = await _api.PostAsync<ApiResponse<AuthResponse>>("api/auth/login", model);
        if (res is null || !res.Success || res.Data is null)
        {
            ViewBag.Error = res?.Message ?? "Login failed.";
            return View(model);
        }

        if (res.Data.User.Role != UserRoles.Admin && res.Data.User.Role != UserRoles.Kitchen)
        {
            ViewBag.Error = "Admin or Kitchen access only.";
            return View(model);
        }

        HttpContext.Session.SetString("JwtToken", res.Data.Token);
        HttpContext.Session.SetString("UserRole", res.Data.User.Role);
        HttpContext.Session.SetString("UserName", res.Data.User.FullName);

        if (res.Data.User.Role == UserRoles.Kitchen)
            return RedirectToAction("Summary", "KitchenPanel");

        return RedirectToAction("Index", "AdminDashboard");
    }

    [HttpPost]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction(nameof(Login));
    }
}
