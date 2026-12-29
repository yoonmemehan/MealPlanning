using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using MealPlanning.Models.DTOs.Auth;
using MealPlanning.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace MealPlanning.Web.Controllers;

public class AuthController : Controller
{
    private readonly ApiClientService _api;

    public AuthController(ApiClientService api)
    {
        _api = api;
    }

    [HttpGet]
    public IActionResult Login()
    {
        if (!string.IsNullOrEmpty(HttpContext.Session.GetString("JwtToken")))
            return RoleDestination(HttpContext.Session.GetString("UserRole") ?? "");

        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginRequestDto model)
    {
        if (!ModelState.IsValid) return View(model);

        var (success, data, msg) = await _api.PostAsync<LoginRequestDto, AuthResponseDto>("api/user/auth/login", model);
        if (!success || data == null)
        {
            ViewBag.Error = msg;
            return View(model);
        }

        await SaveUserSession(data);
        TempData["Success"] = $"မင်္ဂလာပါ {data.FullName}! Login အောင်မြင်ပါသည်။";

        // Employee / Customer ကို Health Profile (သို့) Phase 4B ပြီးလျှင် Menu သို့ ပို့မည်
        return RoleDestination(data.Role);
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Register(RegisterRequestDto model)
    {
        if (!ModelState.IsValid) return View(model);

        var (success, data, msg) = await _api.PostAsync<RegisterRequestDto, AuthResponseDto>("api/user/auth/register", model);
        if (!success || data == null)
        {
            ViewBag.Error = msg;
            return View(model);
        }

        await SaveUserSession(data);
        TempData["Success"] = "External Customer Account ဖွင့်ခြင်း အောင်မြင်ပါသည်။";
        return RoleDestination(data.Role);
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        HttpContext.Session.Clear();
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        TempData["Success"] = "Logout ထွက်ပြီးပါပြီ။";
        return RedirectToAction("Login");
    }

    public IActionResult AccessDenied() => StatusCode(403, "You do not have access to this section.");
    private IActionResult RoleDestination(string role) => role switch {
        "ADMIN" => RedirectToAction("Index", "AdminDashboard"),
        "KITCHEN" => RedirectToAction("Summary", "KitchenPanel"),
        _ => RedirectToAction("Index", "Menu")
    };
    private async Task SaveUserSession(AuthResponseDto data)
    {
        var identity = new ClaimsIdentity(new[] {
            new Claim(ClaimTypes.NameIdentifier, data.UserId.ToString()),
            new Claim(ClaimTypes.Name, data.FullName), new Claim(ClaimTypes.Role, data.Role)
        }, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
        HttpContext.Session.SetString("JwtToken", data.Token);
        HttpContext.Session.SetString("UserName", data.FullName);
        HttpContext.Session.SetString("UserRole", data.Role);
        HttpContext.Session.SetString("EmployeeId", data.EmployeeId ?? "");
    }
}