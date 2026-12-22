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
            return RedirectToAction("Index", "Menu");

        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginRequestDto model)
    {
        if (!ModelState.IsValid) return View(model);

        var (success, data, msg) = await _api.PostAsync<LoginRequestDto, AuthResponseDto>("api/auth/login", model);
        if (!success || data == null)
        {
            ViewBag.Error = msg;
            return View(model);
        }

        SaveUserSession(data);
        TempData["Success"] = $"မင်္ဂလာပါ {data.FullName}! Login အောင်မြင်ပါသည်။";

        // Employee / Customer ကို Health Profile (သို့) Phase 4B ပြီးလျှင် Menu သို့ ပို့မည်
        return RedirectToAction("Preferences", "Profile");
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

        var (success, data, msg) = await _api.PostAsync<RegisterRequestDto, AuthResponseDto>("api/auth/register", model);
        if (!success || data == null)
        {
            ViewBag.Error = msg;
            return View(model);
        }

        SaveUserSession(data);
        TempData["Success"] = "External Customer Account ဖွင့်ခြင်း အောင်မြင်ပါသည်။";
        return RedirectToAction("Preferences", "Profile");
    }

    [HttpPost]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        TempData["Success"] = "Logout ထွက်ပြီးပါပြီ။";
        return RedirectToAction("Login");
    }

    private void SaveUserSession(AuthResponseDto data)
    {
        HttpContext.Session.SetString("JwtToken", data.Token);
        HttpContext.Session.SetString("UserName", data.FullName);
        HttpContext.Session.SetString("UserRole", data.Role);
        HttpContext.Session.SetString("EmployeeId", data.EmployeeId ?? "");
    }
}