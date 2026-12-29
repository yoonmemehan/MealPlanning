using System.Security.Claims;
using MealPlanning.Domain.Services;
using MealPlanning.Models.DTOs.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MealPlanning.Api.Controllers;

[Route("api/user/[controller]")]
[ApiController]
[Authorize] // JWT Token ပါမှ ဝင်ခွင့်ပြု (Private to Logged-in User Only)
public class UserProfileController : ControllerBase
{
    private readonly UserProfileService _profileService;

    public UserProfileController(UserProfileService profileService)
    {
        _profileService = profileService;
    }

    private int GetCurrentUserId() =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> GetProfile()
    {
        var profile = await _profileService.GetProfileAsync(GetCurrentUserId());
        if (profile == null) return NotFound(new { message = "User မတွေ့ပါ။" });
        return Ok(profile);
    }

    [HttpPut("preferences")]
    public async Task<IActionResult> UpdatePreferences([FromBody] UpdatePreferencesRequestDto dto)
    {
        var result = await _profileService.UpdatePreferencesAsync(GetCurrentUserId(), dto.PreferenceIds);
        return Ok(new { message = result.Message });
    }


    [HttpPut]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequestDto dto)
    {
        var result = await _profileService.UpdateProfileAsync(GetCurrentUserId(), dto);
        if (!result.Success) return BadRequest(new { message = result.Message });
        return Ok(new { message = result.Message });
    }

    [HttpPut("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequestDto dto)
    {
        var result = await _profileService.ChangePasswordAsync(GetCurrentUserId(), dto);
        if (!result.Success) return BadRequest(new { message = result.Message });
        return Ok(new { message = result.Message });
    }
}