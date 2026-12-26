using MealPlanning.Models.DTOs.User;
using MealPlanning.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace MealPlanning.Web.Controllers;

[Microsoft.AspNetCore.Authorization.Authorize(Roles = "EMPLOYEE,CUSTOMER")]
public class ProfileController : Controller
{
    private readonly ApiClientService _api;

    public ProfileController(ApiClientService api)
    {
        _api = api;
    }

    // 1. 👤 Account Profile Page (Navbar ညာဘက် လူရုပ်နှိပ်လျှင် ပေါ်မည့် Page)
    [HttpGet]
    public async Task<IActionResult> Account()
    {
        if (string.IsNullOrEmpty(HttpContext.Session.GetString("JwtToken")))
            return RedirectToAction("Login", "Auth");

        var (success, profile, error) = await _api.GetAsync<UserProfileResponseDto>("api/user/userprofile");
        if (!success || profile == null)
        {
            TempData["Error"] = error;
            return RedirectToAction("Login", "Auth");
        }

        return View(profile);
    }

    // 2. 🥗 Health & Allergy Preferences Page (သီးသန့် Page)
    [HttpGet]
    public async Task<IActionResult> Preferences()
    {
        if (string.IsNullOrEmpty(HttpContext.Session.GetString("JwtToken")))
            return RedirectToAction("Login", "Auth");

        var (success, profile, error) = await _api.GetAsync<UserProfileResponseDto>("api/user/userprofile");
        if (!success || profile == null)
        {
            TempData["Error"] = error;
            return RedirectToAction("Login", "Auth");
        }

        return View(profile);
    }

    [HttpPost]
    public async Task<IActionResult> Preferences(List<int>? preferenceIds)
    {
        if (string.IsNullOrEmpty(HttpContext.Session.GetString("JwtToken")))
            return RedirectToAction("Login", "Auth");

        var dto = new UpdatePreferencesRequestDto
        {
            PreferenceIds = preferenceIds ?? new List<int>()
        };

        var (success, message) = await _api.PutAsync("api/user/userprofile/preferences", dto);
        TempData[success ? "Success" : "Error"] = message;
        return RedirectToAction("Preferences");
    }

    [HttpPost]
    public async Task<IActionResult> UpdateProfile(UpdateProfileRequestDto dto)
    {
        if (string.IsNullOrEmpty(HttpContext.Session.GetString("JwtToken")))
            return RedirectToAction("Login", "Auth");

        if (!ModelState.IsValid)
        {
            TempData["Error"] = ModelState.Values.SelectMany(v => v.Errors).First().ErrorMessage;
            return RedirectToAction("Account");
        }

        var (success, message) = await _api.PutAsync("api/user/userprofile", dto);
        if (success)
        {
            HttpContext.Session.SetString("UserName", dto.FullName.Trim());
            TempData["Success"] = message;
        }
        else
        {
            TempData["Error"] = message;
        }

        return RedirectToAction("Account");
    }

    [HttpPost]
    public async Task<IActionResult> ChangePassword(ChangePasswordRequestDto dto)
    {
        if (string.IsNullOrEmpty(HttpContext.Session.GetString("JwtToken")))
            return RedirectToAction("Login", "Auth");

        if (!ModelState.IsValid)
        {
            TempData["Error"] = ModelState.Values.SelectMany(v => v.Errors).First().ErrorMessage;
            return RedirectToAction("Account");
        }

        var (success, message) = await _api.PutAsync("api/user/userprofile/change-password", dto);
        TempData[success ? "Success" : "Error"] = message;
        return RedirectToAction("Account");
    }
}