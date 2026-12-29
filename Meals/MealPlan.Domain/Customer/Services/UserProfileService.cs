using MealPlan.Domain.AppDbContextModels;
using MealPlanning.Models.DTOs.User;
using Microsoft.EntityFrameworkCore;

namespace MealPlanning.Domain.Services;

public class UserProfileService
{
    private readonly AppDbContext _db;

    public UserProfileService(AppDbContext db)
    {
        _db = db;
    }

    // 1. User Profile + Preferences 12 ခု (ရွေးထား/မရွေးထား ပါဝင်) ဆွဲပြရန်
    public async Task<UserProfileResponseDto?> GetProfileAsync(int userId)
    {
        var user = await _db.TblUsers.FirstOrDefaultAsync(u => u.UserId == userId);
        if (user == null) return null;

        var allPrefs = await _db.TblPreferences
            .OrderBy(p => p.Priority)
            .ThenBy(p => p.PreferenceId)
            .ToListAsync();

        var selectedIds = await _db.TblUserPreferences
            .Where(up => up.UserId == userId)
            .Select(up => up.PreferenceId)
            .ToListAsync();

        return new UserProfileResponseDto
        {
            UserId = user.UserId,
            FullName = user.FullName,
            Email = user.Email,
            Phone = user.Phone,
            Role = user.Role,
            EmployeeId = user.EmployeeId,
            Department = user.Department,
            Preferences = allPrefs.Select(p => new PreferenceItemDto
            {
                PreferenceId = p.PreferenceId,
                Type = p.Type,
                Code = p.Code,
                Name = p.Name,
                Priority = p.Priority,
                IsSelected = selectedIds.Contains(p.PreferenceId)
            }).ToList()
        };
    }

    // 2. User ရွေးလိုက်သော Checkbox များကို သိမ်းရန် (Optional — ဗလာဖြစ်လျှင် အကုန်ဖြုတ်မည်)
    public async Task<(bool Success, string Message)> UpdatePreferencesAsync(int userId, List<int> preferenceIds)
    {
        var distinctIds = preferenceIds.Distinct().ToList();

        // ရှိပြီးသား PreferenceId များ ဟုတ်/မဟုတ် စစ်မည်
        var validIds = await _db.TblPreferences
            .Where(p => distinctIds.Contains(p.PreferenceId))
            .Select(p => p.PreferenceId)
            .ToListAsync();

        // အဟောင်းများ ဖျက်ပြီး အသစ်ပြန်ထည့်မည်
        var existing = await _db.TblUserPreferences
            .Where(up => up.UserId == userId)
            .ToListAsync();

        _db.TblUserPreferences.RemoveRange(existing);

        foreach (var prefId in validIds)
        {
            _db.TblUserPreferences.Add(new TblUserPreference
            {
                UserId = userId,
                PreferenceId = prefId,
                CreatedAt = MealPlan.Domain.BusinessClock.Now
            });
        }

        await _db.SaveChangesAsync();
        return (true, "သင့်ကျန်းမာရေးနှင့် အစားအသောက်ကန့်သတ်ချက်များကို သိမ်းဆည်းပြီးပါပြီ။");
    }


    // 3. Update Profile (FullName & Phone သာ ပြင်ခွင့်ပြု — Role/Email/EmployeeId မထိရ)
    public async Task<(bool Success, string Message)> UpdateProfileAsync(int userId, UpdateProfileRequestDto dto)
    {
        var user = await _db.TblUsers.FirstOrDefaultAsync(u => u.UserId == userId);
        if (user == null) return (false, "User မတွေ့ပါ။");

        user.FullName = dto.FullName.Trim();
        user.Phone = dto.Phone.Trim();
        await _db.SaveChangesAsync();

        return (true, "Profile အချက်အလက်များကို ပြင်ဆင်ပြီးပါပြီ။");
    }

    // 4. Change Password (Current Password စစ်ပြီးမှ BCrypt Hash ဖြင့် ပြောင်းမည်)
    public async Task<(bool Success, string Message)> ChangePasswordAsync(int userId, ChangePasswordRequestDto dto)
    {
        var user = await _db.TblUsers.FirstOrDefaultAsync(u => u.UserId == userId);
        if (user == null) return (false, "User မတွေ့ပါ။");

        if (!MealPlan.Domain.Security.AccountSecurity.Verify(dto.CurrentPassword, user.PasswordHash))
            return (false, "လက်ရှိ Password မှားယွင်းနေပါသည်။");

        if (dto.CurrentPassword == dto.NewPassword)
            return (false, "Password အသစ်သည် အဟောင်းနှင့် မတူရပါ။");

        user.PasswordHash = MealPlan.Domain.Security.AccountSecurity.Hash(dto.NewPassword);
        await _db.SaveChangesAsync();

        return (true, "Password ပြောင်းလဲခြင်း အောင်မြင်ပါသည်။");
    }
}