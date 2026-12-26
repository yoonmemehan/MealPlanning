using MealPlan.Domain.AppDbContextModels;
using MealPlanning.Models.DTOs.User;
using Microsoft.EntityFrameworkCore;

namespace MealPlanning.Domain.Services;

public class RecommendationService
{
    private readonly AppDbContext _db;

    public RecommendationService(AppDbContext db)
    {
        _db = db;
    }

    // Published ဖြစ်ပြီးသား ယနေ့နှင့် နောက်ရက်များ၏ Menu စာရင်းအကျဉ်း
    public async Task<List<DailyMenuRecommendationResponseDto>> GetUpcomingMenusAsync(int userId, string userRole)
    {
        var today = DateOnly.FromDateTime(MealPlan.Domain.BusinessClock.Today);
        var menus = await _db.TblDailyMenus
            .Where(m => m.IsPublished == true && m.MenuDate >= today)
            .OrderBy(m => m.MenuDate)
            .ThenBy(m => m.MealType)
            .ToListAsync();

        var results = new List<DailyMenuRecommendationResponseDto>();
        foreach (var menu in menus)
        {
            var evaluated = await BuildMenuRecommendationAsync(menu, userId, userRole);
            results.Add(evaluated);
        }
        return results;
    }

    // သတ်မှတ်ထားသော Date + MealType အတွက် Smart Recommendation ပါသော Menu ဆွဲရန်
    public async Task<DailyMenuRecommendationResponseDto?> GetDailyMenuWithRecommendationsAsync(
        int userId, string userRole, DateOnly date, string mealType)
    {
        var menu = await _db.TblDailyMenus
            .FirstOrDefaultAsync(m =>
                m.MenuDate == date &&
                m.MealType.ToUpper() == mealType.ToUpper() &&
                m.IsPublished == true);

        if (menu == null) return null;

        return await BuildMenuRecommendationAsync(menu, userId, userRole);
    }

    private async Task<DailyMenuRecommendationResponseDto> BuildMenuRecommendationAsync(
        TblDailyMenu menu, int userId, string userRole)
    {
        // 1. User ရွေးထားသော Preferences များ ဆွဲမည်
        var userPrefIds = await _db.TblUserPreferences
            .Where(up => up.UserId == userId)
            .Select(up => up.PreferenceId)
            .ToListAsync();

        var userPrefs = await _db.TblPreferences
            .Where(p => userPrefIds.Contains(p.PreferenceId))
            .ToListAsync();

        // 2. Menu ထဲရှိ Main & Substitute ဟင်းများ ဆွဲမည်
        var menuItems = await _db.TblDailyMenuItems
            .Where(mi => mi.MenuId == menu.MenuId)
            .ToListAsync();

        var foodIds = menuItems.Select(mi => mi.FoodId).ToList();
        var foods = await _db.TblFoods
            .Where(f => foodIds.Contains(f.FoodId) && f.IsActive == true)
            .ToDictionaryAsync(f => f.FoodId);

        // 3. ဟင်းတစ်ပွဲချင်းစီ၏ Allergen Tags များ ဆွဲမည်
        var foodAllergenRows = await _db.TblFoodAllergens
            .Where(fa => foodIds.Contains(fa.FoodId))
            .ToListAsync();

        var allAllergyPrefs = await _db.TblPreferences
            .Where(p => p.Type == "ALLERGY")
            .ToDictionaryAsync(p => p.PreferenceId);

        // 4. ဟင်းတစ်ပွဲချင်းစီကို Rule Engine ဖြင့် စစ်ဆေးမည်
        var evaluatedList = new List<FoodRecommendationDto>();

        foreach (var item in menuItems)
        {
            if (!foods.TryGetValue(item.FoodId, out var food)) continue;

            var allergenPrefsForFood = foodAllergenRows
                .Where(fa => fa.FoodId == food.FoodId && allAllergyPrefs.ContainsKey(fa.PreferenceId))
                .Select(fa => allAllergyPrefs[fa.PreferenceId])
                .ToList();

            var dto = EvaluateSingleFood(food, item.DishRole, userPrefs, allergenPrefsForFood);
            evaluatedList.Add(dto);
        }

        // 5. ဘေးကင်းသော Substitute ဟင်း (RECOMMENDED) ကို ရှာပြီး DANGER/AVOID ဟင်းများတွင် အကြံပြုတွဲပေးမည်
        var safeSubstitute = evaluatedList
            .FirstOrDefault(f => f.DishRole == "SUBSTITUTE" && f.RecommendationStatus == "RECOMMENDED")
            ?? evaluatedList.FirstOrDefault(f => f.RecommendationStatus == "RECOMMENDED");

        if (safeSubstitute != null)
        {
            foreach (var dish in evaluatedList.Where(d => d.RecommendationStatus != "RECOMMENDED"))
            {
                dish.SuggestedSubstituteFoodId = safeSubstitute.FoodId;
                dish.SuggestedSubstituteFoodName = safeSubstitute.Name;
            }
        }

        return new DailyMenuRecommendationResponseDto
        {
            MenuId = menu.MenuId,
            MenuDate = menu.MenuDate,
            MealType = menu.MealType,
            CutoffTime = menu.CutoffTime,
            IsCutoffPassed = MealPlan.Domain.BusinessClock.Now > menu.CutoffTime,
            UserRole = userRole,
            MainDishes = evaluatedList.Where(f => f.DishRole == "MAIN").ToList(),
            SubstituteDishes = evaluatedList.Where(f => f.DishRole == "SUBSTITUTE").ToList()
        };
    }

    // ⭐ Core Priority Rule Engine (Allergy 🔴 > Dietary & Wellness 🟡 > Recommended 🟢)
    private static FoodRecommendationDto EvaluateSingleFood(
        TblFood food,
        string dishRole,
        List<TblPreference> userPrefs,
        List<TblPreference> foodAllergens)
    {
        var reasons = new List<string>();
        bool hasAllergyDanger = false;
        bool hasAvoidWarning = false;

        var userCodes = userPrefs.Select(p => p.Code.ToUpper()).ToHashSet();

        // 🔴 Priority 1: Allergies (အမြင့်ဆုံး ဦးစားပေး)
        foreach (var allergen in foodAllergens)
        {
            if (userCodes.Contains(allergen.Code.ToUpper()))
            {
                hasAllergyDanger = true;
                reasons.Add($"ဓာတ်မတည့်မှု အန္တရာယ်: ဤဟင်းတွင် {allergen.Name} ပါဝင်ပါသည်။");
            }
        }

        // 🟡 Priority 2A: Dietary Restrictions
        if (userCodes.Contains("NO_BEEF") && food.MeatType == "BEEF")
        {
            hasAvoidWarning = true;
            reasons.Add("သင်သည် အမဲသားမစားသူ ဖြစ်ပါသည်။");
        }
        if (userCodes.Contains("NO_PORK") && food.MeatType == "PORK")
        {
            hasAvoidWarning = true;
            reasons.Add("သင်သည် ဝက်သားမစားသူ ဖြစ်ပါသည်။");
        }
        if (userCodes.Contains("VEGETARIAN") && food.IsVegetarian == false)
        {
            hasAvoidWarning = true;
            reasons.Add("သတ်သတ်လွတ် (Vegetarian) ဟင်း မဟုတ်ပါ။");
        }
        if (userCodes.Contains("HALAL") && food.IsHalal == false)
        {
            hasAvoidWarning = true;
            reasons.Add("Halal ဟင်း မဟုတ်ပါ။");
        }

        // 🟡 Priority 2B: Health / Wellness Goals
        if (userCodes.Contains("LOW_SUGAR") && food.SugarLevel == "HIGH")
        {
            hasAvoidWarning = true;
            reasons.Add("အချိုများ (High Sugar) သောကြောင့် ရှောင်သင့်ပါသည်။");
        }
        if (userCodes.Contains("LOW_SALT") && food.SaltLevel == "HIGH")
        {
            hasAvoidWarning = true;
            reasons.Add("အငန်များ (High Salt) သောကြောင့် ရှောင်သင့်ပါသည်။");
        }
        if (userCodes.Contains("LOW_OIL") && food.OilLevel == "HIGH")
        {
            hasAvoidWarning = true;
            reasons.Add("ဆီများ (High Oil) သောကြောင့် ရှောင်သင့်ပါသည်။");
        }
        if (userCodes.Contains("LOW_SPICE") && food.SpiceLevel == "HIGH")
        {
            hasAvoidWarning = true;
            reasons.Add("အစပ်များ (High Spice) သောကြောင့် ရှောင်သင့်ပါသည်။");
        }

        // 🟢 Priority 3: Status ဆုံးဖြတ်ခြင်း
        string status;
        if (hasAllergyDanger)
        {
            status = "DANGER";
        }
        else if (hasAvoidWarning)
        {
            status = "AVOID";
        }
        else
        {
            status = "RECOMMENDED";
            reasons.Add("သင့်ကျန်းမာရေးနှင့် စားသောက်မှုပုံစံအတွက် သင့်တော်ပါသည်။");
        }

        return new FoodRecommendationDto
        {
            FoodId = food.FoodId,
            Name = food.Name,
            Category = food.Category,
            DishRole = dishRole,
            ImageUrl = food.ImageUrl,
            Ingredients = food.Ingredients,
            MeatType = food.MeatType,
            SpiceLevel = food.SpiceLevel,
            OilLevel = food.OilLevel,
            SugarLevel = food.SugarLevel,
            SaltLevel = food.SaltLevel,
            ExternalPrice = food.ExternalPrice,
            Allergens = foodAllergens.Select(a => a.Name).ToList(),
            RecommendationStatus = status,
            Reasons = reasons
        };
    }
}