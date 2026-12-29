using MealPlan.Domain.AppDbContextModels;
using MealPlanning.Models.DTOs.Auth;
using Microsoft.EntityFrameworkCore;

namespace MealPlanning.Domain.Services;

public class AuthService
{
    private readonly AppDbContext _db;

    public AuthService(AppDbContext db)
    {
        _db = db;
    }

    // External Customer Self-Registration
    public async Task<(bool Success, string Message, TblUser? User)> RegisterCustomerAsync(RegisterRequestDto dto)
    {
        var emailExists = await _db.TblUsers.AnyAsync(u => u.Email.ToLower() == dto.Email.ToLower());
        if (emailExists)
            return (false, "ဤ Email ဖြင့် Account ဖွင့်ပြီးသား ဖြစ်နေပါသည်။", null);

        var user = new TblUser
        {
            FullName = dto.FullName.Trim(),
            Email = dto.Email.Trim().ToLower(),
            PasswordHash = MealPlan.Domain.Security.AccountSecurity.Hash(dto.Password),
            Phone = dto.Phone?.Trim(),
            Role = "CUSTOMER",
            IsActive = true,
            CreatedAt = MealPlan.Domain.BusinessClock.Now
        };

        _db.TblUsers.Add(user);
        await _db.SaveChangesAsync();

        return (true, "Account ဖွင့်ခြင်း အောင်မြင်ပါသည်။", user);
    }

    // Login (All 4 Roles: ADMIN, KITCHEN, EMPLOYEE, CUSTOMER)
    public async Task<(bool Success, string Message, TblUser? User)> LoginAsync(LoginRequestDto dto)
    {
        var user = await _db.TblUsers
            .FirstOrDefaultAsync(u => u.Email.ToLower() == dto.Email.Trim().ToLower());

        if (user == null || !MealPlan.Domain.Security.AccountSecurity.Verify(dto.Password, user.PasswordHash))
            return (false, "Email သို့မဟုတ် Password မှားယွင်းနေပါသည်။", null);

        if (!user.IsActive)
            return (false, "ဤ Account ကို ပိတ်ထား (Inactive) ပါသည်။ Admin ထံ ဆက်သွယ်ပါ။", null);

        return (true, "Login အောင်မြင်ပါသည်။", user);
    }

    // Demo Data Seed (Admin ကို မစောင့်ဘဲ User ဘက် တန်းစမ်းနိုင်ရန်)
    public async Task<string> SeedDemoDataAsync()
    {
        if (await _db.TblUsers.AnyAsync())
            return "Demo data ရှိပြီးသား ဖြစ်ပါသည်။";

        var hash = MealPlan.Domain.Security.AccountSecurity.Hash("123456");

        var admin = new TblUser { FullName = "System Admin", Email = "admin@company.com", PasswordHash = hash, Role = "ADMIN", IsActive = true };
        var kitchen = new TblUser { FullName = "Chef Mg Ba", Email = "kitchen@company.com", PasswordHash = hash, Role = "KITCHEN", IsActive = true };
        var emp = new TblUser { FullName = "Mg Mg", Email = "emp1@company.com", PasswordHash = hash, Role = "EMPLOYEE", EmployeeId = "EMP-001", Department = "IT", IsActive = true };
        var cust = new TblUser { FullName = "Su Su", Email = "cust1@gmail.com", PasswordHash = hash, Role = "CUSTOMER", Phone = "09123456789", IsActive = true };

        _db.TblUsers.AddRange(admin, kitchen, emp, cust);
        await _db.SaveChangesAsync();

        var beefCurry = new TblFood
        {
            Name = "အမဲသားနှပ်",
            Category = "LUNCH",
            MeatType = "BEEF",
            OilLevel = "HIGH",
            SaltLevel = "HIGH",
            SpiceLevel = "MEDIUM",
            SugarLevel = "LOW",
            Ingredients = "အမဲသား၊ ကြက်သွန်၊ ဆီ၊ ဟင်းခတ်အမွှေးအကြိုင်",
            ExternalPrice = 4000,
            IsHalal = true,
            IsVegetarian = false,
            IsSubstituteDefault = false,
            IsActive = true
        };
        var teaLeafSalad = new TblFood
        {
            Name = "လက်ဖက်သုပ်နှင့် ကြက်သားကြော်",
            Category = "LUNCH",
            MeatType = "CHICKEN",
            OilLevel = "MEDIUM",
            SaltLevel = "MEDIUM",
            SpiceLevel = "MEDIUM",
            SugarLevel = "LOW",
            Ingredients = "လက်ဖက်၊ မြေပဲ၊ နှမ်း၊ ကြက်သား",
            ExternalPrice = 3500,
            IsHalal = true,
            IsVegetarian = false,
            IsSubstituteDefault = false,
            IsActive = true
        };
        var steamedFish = new TblFood
        {
            Name = "ငါးပေါင်း (ဆီနည်း)",
            Category = "LUNCH",
            MeatType = "FISH",
            OilLevel = "LOW",
            SaltLevel = "LOW",
            SpiceLevel = "LOW",
            SugarLevel = "LOW",
            Ingredients = "ငါး၊ ချင်း၊ ကြက်သွန်ဖြူ၊ နံနံပင်",
            ExternalPrice = 3500,
            IsHalal = true,
            IsVegetarian = false,
            IsSubstituteDefault = true,
            IsActive = true
        };
        var vegStirFry = new TblFood
        {
            Name = "ဟင်းသီးဟင်းရွက်စုံကြော်",
            Category = "LUNCH",
            MeatType = "NONE",
            OilLevel = "LOW",
            SaltLevel = "LOW",
            SpiceLevel = "LOW",
            SugarLevel = "LOW",
            Ingredients = "မုန်ညင်း၊ ဘရိုကိုလီ၊ မုန်လာဥနီ၊ မှို",
            ExternalPrice = 2500,
            IsHalal = true,
            IsVegetarian = true,
            IsSubstituteDefault = true,
            IsActive = true
        };

        _db.TblFoods.AddRange(beefCurry, teaLeafSalad, steamedFish, vegStirFry);
        await _db.SaveChangesAsync();

        // လက်ဖက်သုပ် တွင် PEANUT Allergy (Code = 'PEANUT') တွဲမည်
        var peanutPref = await _db.TblPreferences.FirstOrDefaultAsync(p => p.Code == "PEANUT");
        if (peanutPref != null)
        {
            _db.TblFoodAllergens.Add(new TblFoodAllergen { FoodId = teaLeafSalad.FoodId, PreferenceId = peanutPref.PreferenceId });
            await _db.SaveChangesAsync();
        }

        // ယနေ့ Lunch Menu (Main ၂ မျိုး + Substitute ၂ မျိုး)
        var lunchMenu = new TblDailyMenu
        {
            MenuDate = DateOnly.FromDateTime(MealPlan.Domain.BusinessClock.Today),
            MealType = "LUNCH",
            CutoffTime = MealPlan.Domain.BusinessClock.Today.AddHours(23).AddMinutes(59),
            IsPublished = true,
            CreatedBy = admin.UserId
        };
        _db.TblDailyMenus.Add(lunchMenu);
        await _db.SaveChangesAsync();

        _db.TblDailyMenuItems.AddRange(
            new TblDailyMenuItem { MenuId = lunchMenu.MenuId, FoodId = beefCurry.FoodId, DishRole = "MAIN" },
            new TblDailyMenuItem { MenuId = lunchMenu.MenuId, FoodId = teaLeafSalad.FoodId, DishRole = "MAIN" },
            new TblDailyMenuItem { MenuId = lunchMenu.MenuId, FoodId = steamedFish.FoodId, DishRole = "SUBSTITUTE" },
            new TblDailyMenuItem { MenuId = lunchMenu.MenuId, FoodId = vegStirFry.FoodId, DishRole = "SUBSTITUTE" }
        );
        await _db.SaveChangesAsync();

        return "Demo Users (password: 123456), Foods 4 မျိုး နှင့် ယနေ့ Lunch Menu ထည့်သွင်းပြီးပါပြီ!";
    }
}