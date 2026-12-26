using Microsoft.EntityFrameworkCore;
using MealPlan.Domain.AppDbContextModels;
using SmartCateenManagement.Domain.Auth;
using SmartCateenManagement.Model.Admin;
using SmartCateenManagement.Model.Auth;
using SmartCateenManagement.Model.Common;

namespace SmartCateenManagement.Domain.Admin;

public class AccountService : IAccountService
{
    private readonly AppDbContext _db;

    public AccountService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ApiResponse<UserProfileDto>> CreateEmployeeAsync(CreateEmployeeRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        if (await _db.TblUsers.AnyAsync(u => u.Email.ToLower() == email))
            return ApiResponse<UserProfileDto>.Fail("Email already exists.");

        if (await _db.TblUsers.AnyAsync(u => u.EmployeeId == request.EmployeeId.Trim()))
            return ApiResponse<UserProfileDto>.Fail("Employee ID already exists.");

        var user = new TblUser
        {
            FullName = request.FullName.Trim(),
            Email = email,
            PasswordHash = PasswordHelper.HashPassword(request.Password),
            Phone = request.Phone?.Trim(),
            Role = UserRoles.Employee,
            EmployeeId = request.EmployeeId.Trim(),
            Department = request.Department.Trim(),
            IsActive = true,
            CreatedAt = MealPlan.Domain.BusinessClock.Now
        };

        _db.TblUsers.Add(user);
        await _db.SaveChangesAsync();

        return ApiResponse<UserProfileDto>.Ok(AuthService.ToProfileDto(user), "Employee account created.");
    }

    public async Task<ApiResponse<UserProfileDto>> CreateKitchenAsync(CreateKitchenRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        if (await _db.TblUsers.AnyAsync(u => u.Email.ToLower() == email))
            return ApiResponse<UserProfileDto>.Fail("Email already exists.");

        var user = new TblUser
        {
            FullName = request.FullName.Trim(),
            Email = email,
            PasswordHash = PasswordHelper.HashPassword(request.Password),
            Phone = request.Phone?.Trim(),
            Role = UserRoles.Kitchen,
            IsActive = true,
            CreatedAt = MealPlan.Domain.BusinessClock.Now
        };

        _db.TblUsers.Add(user);
        await _db.SaveChangesAsync();

        return ApiResponse<UserProfileDto>.Ok(AuthService.ToProfileDto(user), "Kitchen account created.");
    }

    public async Task<ApiResponse<UserProfileDto>> SetAccountStatusAsync(int userId, bool isActive)
    {
        var user = await _db.TblUsers.FirstOrDefaultAsync(u => u.UserId == userId);
        if (user is null)
            return ApiResponse<UserProfileDto>.Fail("User not found.");

        user.IsActive = isActive;
        await _db.SaveChangesAsync();

        var statusText = isActive ? "activated" : "deactivated";
        return ApiResponse<UserProfileDto>.Ok(AuthService.ToProfileDto(user), $"Account {statusText}.");
    }

    public async Task<ApiResponse<List<UserProfileDto>>> GetUsersAsync(string? role = null)
    {
        var query = _db.TblUsers.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(role))
            query = query.Where(u => u.Role == role.Trim());

        var users = await query
            .OrderByDescending(u => u.CreatedAt)
            .Select(u => new UserProfileDto
            {
                UserId = u.UserId,
                FullName = u.FullName,
                Email = u.Email,
                Phone = u.Phone,
                Role = u.Role,
                EmployeeId = u.EmployeeId,
                Department = u.Department,
                IsActive = u.IsActive,
                CreatedAt = u.CreatedAt
            })
            .ToListAsync();

        return ApiResponse<List<UserProfileDto>>.Ok(users);
    }
}
