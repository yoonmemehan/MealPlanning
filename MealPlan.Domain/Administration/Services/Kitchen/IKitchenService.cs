using SmartCateenManagement.Model.Common;
using SmartCateenManagement.Model.Kitchen;

namespace SmartCateenManagement.Domain.Kitchen;

public interface IKitchenService
{
    Task<ApiResponse<DailyCookingSummaryDto>> GetDailyCookingSummaryAsync(DateOnly date, string? mealType = null);
    Task<byte[]> ExportDailySummaryCsvAsync(DateOnly date, string? mealType = null, string? customerRole = null);
    Task<byte[]> ExportDailySummaryExcelAsync(DateOnly date, string? mealType = null, string? customerRole = null);
}
