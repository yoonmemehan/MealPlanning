using Microsoft.EntityFrameworkCore;
using MealPlan.Domain.AppDbContextModels;
using SmartCateenManagement.Model.Common;
using SmartCateenManagement.Model.Food;
using SmartCateenManagement.Model.Menu;

namespace SmartCateenManagement.Domain.Menu;

public class MenuService : IMenuService
{
    private readonly AppDbContext _db;

    public MenuService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ApiResponse<DailyMenuDto>> SaveMenuAsync(int adminUserId, SaveDailyMenuRequest request)
    {
        var mealType = request.MealType.Trim().ToUpperInvariant();
        var mainIds = request.MainFoodIds.Distinct().ToList();
        var subIds = request.SubstituteFoodIds.Distinct().ToList();

        if (mainIds.Count is < 1 or > 2)
            return ApiResponse<DailyMenuDto>.Fail("Main dishes must be 1 to 2 items.");

        if (subIds.Count is < 1 or > 2)
            return ApiResponse<DailyMenuDto>.Fail("Substitute dishes must be 1 to 2 items.");

        if (mainIds.Intersect(subIds).Any())
            return ApiResponse<DailyMenuDto>.Fail("Main and Substitute dishes cannot overlap.");

        var allIds = mainIds.Concat(subIds).ToList();
        if (await _db.TblFoods.CountAsync(f => allIds.Contains(f.FoodId) && f.IsActive) != allIds.Count)
            return ApiResponse<DailyMenuDto>.Fail("Choose active foods for every menu item.");
        var menu = await _db.TblDailyMenus
            .Include(m => m.TblDailyMenuItems)
            .FirstOrDefaultAsync(m => m.MenuDate == request.MenuDate && m.MealType == mealType);

        if (menu is null)
        {
            menu = new TblDailyMenu
            {
                MenuDate = request.MenuDate,
                MealType = mealType,
                CutoffTime = request.CutoffTime,
                IsPublished = request.IsPublished,
                CreatedBy = adminUserId,
                CreatedAt = MealPlan.Domain.BusinessClock.Now
            };
            _db.TblDailyMenus.Add(menu);
        }
        else
        {
            menu.CutoffTime = request.CutoffTime;
            menu.IsPublished = request.IsPublished;
            _db.TblDailyMenuItems.RemoveRange(menu.TblDailyMenuItems);
        }

        foreach (var foodId in mainIds)
        {
            menu.TblDailyMenuItems.Add(new TblDailyMenuItem
            {
                FoodId = foodId,
                DishRole = DishRoles.Main
            });
        }

        foreach (var foodId in subIds)
        {
            menu.TblDailyMenuItems.Add(new TblDailyMenuItem
            {
                FoodId = foodId,
                DishRole = DishRoles.Substitute
            });
        }

        await _db.SaveChangesAsync();
        return await GetMenuByIdAsync(menu.MenuId);
    }

    public async Task<ApiResponse<DailyMenuDto>> PublishMenuAsync(int menuId, bool isPublished)
    {
        var menu = await _db.TblDailyMenus.FirstOrDefaultAsync(m => m.MenuId == menuId);
        if (menu is null)
            return ApiResponse<DailyMenuDto>.Fail("Menu not found.");

        menu.IsPublished = isPublished;
        await _db.SaveChangesAsync();

        return await GetMenuByIdAsync(menu.MenuId);
    }

    public async Task<ApiResponse<List<DailyMenuDto>>> GetDailyMenusAsync(DateOnly date, bool onlyPublished = false)
    {
        var query = BaseMenuQuery().Where(m => m.MenuDate == date);
        if (onlyPublished)
            query = query.Where(m => m.IsPublished);

        var menus = await query.OrderBy(m => m.MealType).ToListAsync();
        return ApiResponse<List<DailyMenuDto>>.Ok(menus.Select(ToMenuDto).ToList());
    }

    public async Task<ApiResponse<List<DailyMenuDto>>> GetUpcomingMenusAsync(DateOnly fromDate, bool onlyPublished = false)
    {
        var query = BaseMenuQuery().Where(m => m.MenuDate > fromDate);
        if (onlyPublished)
            query = query.Where(m => m.IsPublished);

        var menus = await query.OrderBy(m => m.MenuDate).ThenBy(m => m.MealType).ToListAsync();
        return ApiResponse<List<DailyMenuDto>>.Ok(menus.Select(ToMenuDto).ToList());
    }

    public async Task<ApiResponse<DailyMenuDto>> GetMenuByIdAsync(int menuId)
    {
        var menu = await BaseMenuQuery().FirstOrDefaultAsync(m => m.MenuId == menuId);
        if (menu is null)
            return ApiResponse<DailyMenuDto>.Fail("Menu not found.");

        return ApiResponse<DailyMenuDto>.Ok(ToMenuDto(menu));
    }

    private IQueryable<TblDailyMenu> BaseMenuQuery() =>
        _db.TblDailyMenus
            .AsNoTracking()
            .Include(m => m.TblDailyMenuItems)
                .ThenInclude(mi => mi.Food)
                    .ThenInclude(f => f.TblFoodAllergens)
                        .ThenInclude(fa => fa.Preference);

    private static DailyMenuDto ToMenuDto(TblDailyMenu m)
    {
        var items = m.TblDailyMenuItems.Select(mi => new MenuItemDto
        {
            MenuItemId = mi.MenuItemId,
            FoodId = mi.FoodId,
            DishRole = mi.DishRole,
            Food = new FoodDto
            {
                FoodId = mi.Food.FoodId,
                Name = mi.Food.Name,
                Category = mi.Food.Category,
                ImageUrl = mi.Food.ImageUrl,
                Ingredients = mi.Food.Ingredients,
                MeatType = mi.Food.MeatType,
                IsVegetarian = mi.Food.IsVegetarian,
                IsHalal = mi.Food.IsHalal,
                SpiceLevel = mi.Food.SpiceLevel,
                OilLevel = mi.Food.OilLevel,
                SugarLevel = mi.Food.SugarLevel,
                SaltLevel = mi.Food.SaltLevel,
                ExternalPrice = mi.Food.ExternalPrice,
                IsSubstituteDefault = mi.Food.IsSubstituteDefault,
                IsActive = mi.Food.IsActive,
                CreatedAt = mi.Food.CreatedAt,
                Allergens = mi.Food.TblFoodAllergens.Select(fa => new AllergenDto
                {
                    PreferenceId = fa.PreferenceId,
                    Name = fa.Preference?.Name ?? string.Empty
                }).ToList()
            }
        }).ToList();

        return new DailyMenuDto
        {
            MenuId = m.MenuId,
            MenuDate = m.MenuDate,
            MealType = m.MealType,
            CutoffTime = m.CutoffTime,
            IsPublished = m.IsPublished,
            CreatedBy = m.CreatedBy,
            CreatedAt = m.CreatedAt,
            MainDishes = items.Where(i => i.DishRole == DishRoles.Main).ToList(),
            SubstituteDishes = items.Where(i => i.DishRole == DishRoles.Substitute).ToList()
        };
    }
}
