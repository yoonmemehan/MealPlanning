using SmartCateenManagement.Model.Admin;
using SmartCateenManagement.Model.Common;

namespace SmartCateenManagement.Domain.Admin;

public interface IDashboardService
{
    Task<ApiResponse<AdminDashboardDto>> GetDashboardAsync(int trendDays = 14);
    Task<ApiResponse<List<FeedbackItemDto>>> GetFeedbacksAsync();
}
