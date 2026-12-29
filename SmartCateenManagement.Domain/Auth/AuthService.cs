using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SmartCateenManagement.Database.AppDbContextModels;
using SmartCateenManagement.Model.Auth;
using SmartCateenManagement.Model.Common;

namespace SmartCateenManagement.Domain.Auth;

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;

    public AuthService(AppDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    public async Task<ApiResponse<AuthResponse>> RegisterExternalAsync(RegisterRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        if (await _db.TblUsers.AnyAsync(u => u.Email.ToLower() == email))
            return ApiResponse<AuthResponse>.Fail("Email is already registered.");

        var user = new TblUser
        {
            FullName = request.FullName.Trim(),
            Email = email,
            PasswordHash = PasswordHelper.HashPassword(request.Password),
            Phone = request.Phone?.Trim(),
            Role = UserRoles.External,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _db.TblUsers.Add(user);
        await _db.SaveChangesAsync();

        return ApiResponse<AuthResponse>.Ok(BuildAuthResponse(user), "Registration successful.");
    }

    public async Task<ApiResponse<AuthResponse>> LoginAsync(LoginRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await _db.TblUsers.FirstOrDefaultAsync(u => u.Email.ToLower() == email);

        if (user is null || !PasswordHelper.VerifyPassword(request.Password, user.PasswordHash))
            return ApiResponse<AuthResponse>.Fail("Invalid email or password.");

        if (!user.IsActive)
            return ApiResponse<AuthResponse>.Fail("Account is inactive. Please contact Admin.");

        return ApiResponse<AuthResponse>.Ok(BuildAuthResponse(user), "Login successful.");
    }

    public async Task<ApiResponse<UserProfileDto>> GetProfileAsync(int userId)
    {
        var user = await _db.TblUsers.AsNoTracking().FirstOrDefaultAsync(u => u.UserId == userId);
        if (user is null)
            return ApiResponse<UserProfileDto>.Fail("User not found.");

        return ApiResponse<UserProfileDto>.Ok(ToProfileDto(user));
    }

    public async Task<ApiResponse<UserProfileDto>> UpdateProfileAsync(int userId, UpdateProfileRequest request)
    {
        var user = await _db.TblUsers.FirstOrDefaultAsync(u => u.UserId == userId);
        if (user is null)
            return ApiResponse<UserProfileDto>.Fail("User not found.");

        user.FullName = request.FullName.Trim();
        user.Phone = request.Phone?.Trim();
        await _db.SaveChangesAsync();

        return ApiResponse<UserProfileDto>.Ok(ToProfileDto(user), "Profile updated.");
    }

    private AuthResponse BuildAuthResponse(TblUser user)
    {
        var jwtKey = _config["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key is not configured.");
        var issuer = _config["Jwt:Issuer"] ?? "SmartCanteenApi";
        var audience = _config["Jwt:Audience"] ?? "SmartCanteenWeb";
        var expiresMinutes = int.TryParse(_config["Jwt:ExpiresInMinutes"], out var m) ? m : 480;

        var expiresAt = DateTime.UtcNow.AddMinutes(expiresMinutes);
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Role, user.Role)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: creds);

        return new AuthResponse
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            ExpiresAt = expiresAt,
            User = ToProfileDto(user)
        };
    }

    public static UserProfileDto ToProfileDto(TblUser user) => new()
    {
        UserId = user.UserId,
        FullName = user.FullName,
        Email = user.Email,
        Phone = user.Phone,
        Role = user.Role,
        EmployeeId = user.EmployeeId,
        Department = user.Department,
        IsActive = user.IsActive,
        CreatedAt = user.CreatedAt
    };
}
