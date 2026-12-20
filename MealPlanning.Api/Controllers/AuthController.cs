using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using MealPlanning.Database.AppDbContextModels;
using MealPlanning.Domain.Services;
using MealPlanning.Models.DTOs.Auth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace MealPlanning.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;
    private readonly IConfiguration _config;

    public AuthController(AuthService authService, IConfiguration config)
    {
        _authService = authService;
        _config = config;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequestDto dto)
    {
        var result = await _authService.RegisterCustomerAsync(dto);
        if (!result.Success || result.User == null)
            return BadRequest(new { message = result.Message });

        return Ok(BuildAuthResponse(result.User));
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto dto)
    {
        var result = await _authService.LoginAsync(dto);
        if (!result.Success || result.User == null)
            return Unauthorized(new { message = result.Message });

        return Ok(BuildAuthResponse(result.User));
    }

    // ၁ ကြိမ် Run ပြီး Demo Data ထည့်ရန်
    [HttpPost("seed-demo")]
    public async Task<IActionResult> SeedDemo()
    {
        var msg = await _authService.SeedDemoDataAsync();
        return Ok(new { message = msg });
    }

    private AuthResponseDto BuildAuthResponse(TblUser user)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expireMinutes = int.Parse(_config["Jwt:ExpireMinutes"] ?? "480");

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.Now.AddMinutes(expireMinutes),
            signingCredentials: creds
        );

        return new AuthResponseDto
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            UserId = user.UserId,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role,
            EmployeeId = user.EmployeeId,
            Department = user.Department
        };
    }
}