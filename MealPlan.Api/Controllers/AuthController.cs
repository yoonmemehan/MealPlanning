using System.Security.Claims;
using MealPlan.Api.Auth;
using MealPlan.Domain.AppDbContextModels;
using MealPlan.Domain.Security;
using MealPlanning.Models.DTOs.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace MealPlan.Api.Controllers;
[ApiController]
[Route("api/auth")]
[Route("api/user/auth")]
[Route("api/admin/auth")]
public sealed class AuthController(AppDbContext db, TokenService tokens) : ControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequestDto request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var users = await db.TblUsers.Where(u => u.Email.ToLower() == email).Take(2).ToListAsync();
        if (users.Count != 1 || !AccountSecurity.Verify(request.Password, users[0].PasswordHash))
            return Unauthorized(new { success = false, message = "Invalid email or password." });
        var user = users[0];
        if (!user.IsActive) return Unauthorized(new { success = false, message = "Account is inactive." });
        var role = AccountSecurity.NormalizeRole(user.Role);
        if (role is not ("ADMIN" or "KITCHEN" or "EMPLOYEE" or "CUSTOMER")) return Forbid();
        if (AccountSecurity.NeedsUpgrade(user.PasswordHash)) user.PasswordHash = AccountSecurity.Hash(request.Password);
        user.Role = role;
        await db.SaveChangesAsync();
        return Ok(BuildResponse(user));
    }
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequestDto request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        if (await db.TblUsers.AnyAsync(u => u.Email.ToLower() == email))
            return Conflict(new { success = false, message = "Email already registered." });
        var user = new TblUser { FullName = request.FullName.Trim(), Email = email,
            PasswordHash = AccountSecurity.Hash(request.Password), Phone = request.Phone?.Trim(),
            Role = "CUSTOMER", IsActive = true, CreatedAt = MealPlan.Domain.BusinessClock.Now };
        db.TblUsers.Add(user);
        await db.SaveChangesAsync();
        return Ok(BuildResponse(user));
    }
    private object BuildResponse(TblUser user)
    {
        var token = tokens.CreateToken(user.UserId, user.Email, user.Role, user.FullName);
        var profile = new { user.UserId, user.FullName, user.Email, user.Phone, user.Role, user.EmployeeId, user.Department };
        // Preserve the flat customer DTO, nested root DTO, and admin envelope on one login flow.
        return new { success = true, message = "Signed in.", token, user.UserId, user.FullName, user.Email,
            user.Role, user.EmployeeId, user.Department, user = profile,
            data = new { token, expiresAt = DateTime.UtcNow.AddHours(8), user = profile } };
    }
    [Authorize, HttpGet("profile")]
    public async Task<IActionResult> Profile() => Ok(await db.TblUsers.Where(u => u.UserId == int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!))
        .Select(u => new { u.UserId, u.FullName, u.Email, u.Phone, u.Role, u.EmployeeId, u.Department }).SingleAsync());
    [Authorize, HttpPost("logout")]
    public IActionResult Logout() => Ok(new { success = true, message = "Signed out." });
}
