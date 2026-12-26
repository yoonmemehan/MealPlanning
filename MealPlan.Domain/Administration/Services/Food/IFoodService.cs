using SmartCateenManagement.Model.Common;
using SmartCateenManagement.Model.Food;

namespace SmartCateenManagement.Domain.Food;

public interface IFoodService
{
    Task<ApiResponse<FoodDto>> CreateFoodAsync(CreateFoodRequest request);
    Task<ApiResponse<List<FoodDto>>> GetFoodsAsync(string? category = null, bool? isActive = null);
    Task<ApiResponse<FoodDto>> GetFoodByIdAsync(int foodId);
    Task<ApiResponse<FoodDto>> UpdateFoodAsync(int foodId, UpdateFoodRequest request);
    Task<ApiResponse<FoodDto>> SetFoodStatusAsync(int foodId, bool isActive);
}
