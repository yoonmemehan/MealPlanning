using Microsoft.EntityFrameworkCore;
using MealPlan.Domain.AppDbContextModels;
using SmartCateenManagement.Model.Common;
using SmartCateenManagement.Model.Food;

namespace SmartCateenManagement.Domain.Food;

public class FoodService : IFoodService
{
    private readonly AppDbContext _db;

    public FoodService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ApiResponse<FoodDto>> CreateFoodAsync(CreateFoodRequest request)
    {
        var food = new TblFood
        {
            Name = request.Name.Trim(),
            Category = request.Category.Trim().ToUpperInvariant(),
            ImageUrl = request.ImageUrl?.Trim(),
            Ingredients = request.Ingredients?.Trim(),
            MeatType = request.MeatType.Trim().ToUpperInvariant(),
            IsVegetarian = request.IsVegetarian,
            IsHalal = request.IsHalal,
            SpiceLevel = request.SpiceLevel.Trim().ToUpperInvariant(),
            OilLevel = request.OilLevel.Trim().ToUpperInvariant(),
            SugarLevel = request.SugarLevel.Trim().ToUpperInvariant(),
            SaltLevel = request.SaltLevel.Trim().ToUpperInvariant(),
            ExternalPrice = request.ExternalPrice,
            IsSubstituteDefault = request.IsSubstituteDefault,
            IsActive = true,
            CreatedAt = MealPlan.Domain.BusinessClock.Now
        };

        if (request.AllergenPreferenceIds.Count > 0)
        {
            foreach (var prefId in request.AllergenPreferenceIds.Distinct())
            {
                food.TblFoodAllergens.Add(new TblFoodAllergen { PreferenceId = prefId });
            }
        }

        _db.TblFoods.Add(food);
        await _db.SaveChangesAsync();

        return await GetFoodByIdAsync(food.FoodId);
    }

    public async Task<ApiResponse<List<FoodDto>>> GetFoodsAsync(string? category = null, bool? isActive = null)
    {
        var query = _db.TblFoods
            .AsNoTracking()
            .Include(f => f.TblFoodAllergens)
                .ThenInclude(fa => fa.Preference)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(f => f.Category == category.Trim());

        if (isActive.HasValue)
            query = query.Where(f => f.IsActive == isActive.Value);

        var foods = await query
            .OrderByDescending(f => f.CreatedAt)
            .Select(f => ToFoodDto(f))
            .ToListAsync();

        return ApiResponse<List<FoodDto>>.Ok(foods);
    }

    public async Task<ApiResponse<FoodDto>> GetFoodByIdAsync(int foodId)
    {
        var food = await _db.TblFoods
            .AsNoTracking()
            .Include(f => f.TblFoodAllergens)
                .ThenInclude(fa => fa.Preference)
            .FirstOrDefaultAsync(f => f.FoodId == foodId);

        if (food is null)
            return ApiResponse<FoodDto>.Fail("Food not found.");

        return ApiResponse<FoodDto>.Ok(ToFoodDto(food));
    }

    public async Task<ApiResponse<FoodDto>> UpdateFoodAsync(int foodId, UpdateFoodRequest request)
    {
        var food = await _db.TblFoods
            .Include(f => f.TblFoodAllergens)
            .FirstOrDefaultAsync(f => f.FoodId == foodId);

        if (food is null)
            return ApiResponse<FoodDto>.Fail("Food not found.");

        food.Name = request.Name.Trim();
        food.Category = request.Category.Trim().ToUpperInvariant();
        food.ImageUrl = request.ImageUrl?.Trim();
        food.Ingredients = request.Ingredients?.Trim();
        food.MeatType = request.MeatType.Trim().ToUpperInvariant();
        food.IsVegetarian = request.IsVegetarian;
        food.IsHalal = request.IsHalal;
        food.SpiceLevel = request.SpiceLevel.Trim().ToUpperInvariant();
        food.OilLevel = request.OilLevel.Trim().ToUpperInvariant();
        food.SugarLevel = request.SugarLevel.Trim().ToUpperInvariant();
        food.SaltLevel = request.SaltLevel.Trim().ToUpperInvariant();
        food.ExternalPrice = request.ExternalPrice;
        food.IsSubstituteDefault = request.IsSubstituteDefault;

        _db.TblFoodAllergens.RemoveRange(food.TblFoodAllergens);
        foreach (var prefId in request.AllergenPreferenceIds.Distinct())
        {
            food.TblFoodAllergens.Add(new TblFoodAllergen { FoodId = food.FoodId, PreferenceId = prefId });
        }

        await _db.SaveChangesAsync();
        return await GetFoodByIdAsync(food.FoodId);
    }

    public async Task<ApiResponse<FoodDto>> SetFoodStatusAsync(int foodId, bool isActive)
    {
        var food = await _db.TblFoods.FirstOrDefaultAsync(f => f.FoodId == foodId);
        if (food is null)
            return ApiResponse<FoodDto>.Fail("Food not found.");

        food.IsActive = isActive;
        await _db.SaveChangesAsync();

        return await GetFoodByIdAsync(food.FoodId);
    }

    private static FoodDto ToFoodDto(TblFood f) => new()
    {
        FoodId = f.FoodId,
        Name = f.Name,
        Category = f.Category,
        ImageUrl = f.ImageUrl,
        Ingredients = f.Ingredients,
        MeatType = f.MeatType,
        IsVegetarian = f.IsVegetarian,
        IsHalal = f.IsHalal,
        SpiceLevel = f.SpiceLevel,
        OilLevel = f.OilLevel,
        SugarLevel = f.SugarLevel,
        SaltLevel = f.SaltLevel,
        ExternalPrice = f.ExternalPrice,
        IsSubstituteDefault = f.IsSubstituteDefault,
        IsActive = f.IsActive,
        CreatedAt = f.CreatedAt,
        Allergens = f.TblFoodAllergens.Select(fa => new AllergenDto
        {
            PreferenceId = fa.PreferenceId,
            Name = fa.Preference?.Name ?? string.Empty
        }).ToList()
    };
}
