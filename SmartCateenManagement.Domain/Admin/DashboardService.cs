using Microsoft.EntityFrameworkCore;
using SmartCateenManagement.Database.AppDbContextModels;
using SmartCateenManagement.Model.Admin;
using SmartCateenManagement.Model.Auth;
using SmartCateenManagement.Model.Common;

namespace SmartCateenManagement.Domain.Admin;

public class DashboardService : IDashboardService
{
    private readonly AppDbContext _db;

    public DashboardService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ApiResponse<AdminDashboardDto>> GetDashboardAsync(int trendDays = 14)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var monthStart = new DateOnly(today.Year, today.Month, 1);
        var trendStart = today.AddDays(-(Math.Max(trendDays, 1) - 1));

        var orders = await _db.TblOrders
            .AsNoTracking()
            .Include(o => o.Menu)
            .Include(o => o.User)
            .Where(o => o.OrderStatus != "Cancelled")
            .ToListAsync();

        var activeMealOrders = orders.Where(o => o.OrderStatus != "Skipped" && o.SelectionType != "Skipped").ToList();
        var skippedCount = orders.Count(o => o.OrderStatus == "Skipped" || o.SelectionType == "Skipped");

        var todayOrders = activeMealOrders.Count(o => o.Menu.MenuDate == today);
        var monthlyOrders = activeMealOrders.Count(o => o.Menu.MenuDate >= monthStart && o.Menu.MenuDate <= today);
        var externalRevenue = activeMealOrders
            .Where(o => o.User.Role == UserRoles.External && o.PaymentStatus == "Paid")
            .Sum(o => o.TotalPrice);

        var feedbacks = await _db.TblMealFeedbacks
            .AsNoTracking()
            .Include(f => f.User)
            .Include(f => f.Food)
            .OrderByDescending(f => f.CreatedAt)
            .ToListAsync();

        var avgRating = feedbacks.Count > 0 ? Math.Round(feedbacks.Average(f => f.Rating), 2) : 0;

        var dailyTrend = activeMealOrders
            .Where(o => o.Menu.MenuDate >= trendStart && o.Menu.MenuDate <= today)
            .GroupBy(o => o.Menu.MenuDate)
            .OrderBy(g => g.Key)
            .Select(g => new DailyOrderTrendDto
            {
                Date = g.Key,
                OrderCount = g.Count()
            })
            .ToList();

        var topRatedFoods = feedbacks
            .GroupBy(f => new { f.FoodId, f.Food.Name })
            .Select(g => new TopRatedFoodDto
            {
                FoodId = g.Key.FoodId,
                FoodName = g.Key.Name,
                AverageRating = Math.Round(g.Average(x => x.Rating), 2),
                RatingCount = g.Count()
            })
            .OrderByDescending(x => x.AverageRating)
            .ThenByDescending(x => x.RatingCount)
            .Take(10)
            .ToList();

        var recentFeedbacks = feedbacks.Take(20).Select(ToFeedbackDto).ToList();

        var dashboard = new AdminDashboardDto
        {
            Summary = new DashboardSummaryDto
            {
                TodayOrders = todayOrders,
                MonthlyOrders = monthlyOrders,
                ExternalSalesRevenue = externalRevenue,
                SkippedMealsCount = skippedCount,
                AverageRating = avgRating
            },
            DailyOrderTrend = dailyTrend,
            TopRatedFoods = topRatedFoods,
            RecentFeedbacks = recentFeedbacks
        };

        return ApiResponse<AdminDashboardDto>.Ok(dashboard);
    }

    public async Task<ApiResponse<List<FeedbackItemDto>>> GetFeedbacksAsync()
    {
        var feedbacks = await _db.TblMealFeedbacks
            .AsNoTracking()
            .Include(f => f.User)
            .Include(f => f.Food)
            .OrderByDescending(f => f.CreatedAt)
            .Select(f => ToFeedbackDto(f))
            .ToListAsync();

        return ApiResponse<List<FeedbackItemDto>>.Ok(feedbacks);
    }

    private static FeedbackItemDto ToFeedbackDto(TblMealFeedback f) => new()
    {
        FeedbackId = f.FeedbackId,
        OrderId = f.OrderId,
        UserName = f.User?.FullName ?? string.Empty,
        FoodName = f.Food?.Name ?? string.Empty,
        Rating = f.Rating,
        Comment = f.Comment,
        CreatedAt = f.CreatedAt
    };
}
