using SmartCateenManagement.Model.Common;
using SmartCateenManagement.Model.Menu;

namespace SmartCateenManagement.Domain.Menu;

public interface IMenuService
{
    Task<ApiResponse<DailyMenuDto>> SaveMenuAsync(int adminUserId, SaveDailyMenuRequest request);
    Task<ApiResponse<DailyMenuDto>> PublishMenuAsync(int menuId, bool isPublished);
    Task<ApiResponse<List<DailyMenuDto>>> GetDailyMenusAsync(DateOnly date, bool onlyPublished = false);
    Task<ApiResponse<List<DailyMenuDto>>> GetUpcomingMenusAsync(DateOnly fromDate, bool onlyPublished = false);
    Task<ApiResponse<DailyMenuDto>> GetMenuByIdAsync(int menuId);
}
