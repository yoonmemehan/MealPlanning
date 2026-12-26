namespace SmartCateenManagement.Model.Admin;

public class DashboardSummaryDto
{
    public int TodayOrders { get; set; }
    public int MonthlyOrders { get; set; }
    public decimal ExternalSalesRevenue { get; set; }
    public int SkippedMealsCount { get; set; }
    public double AverageRating { get; set; }
}

public class DailyOrderTrendDto
{
    public DateOnly Date { get; set; }
    public int OrderCount { get; set; }
}

public class TopRatedFoodDto
{
    public int FoodId { get; set; }
    public string FoodName { get; set; } = string.Empty;
    public double AverageRating { get; set; }
    public int RatingCount { get; set; }
}

public class FeedbackItemDto
{
    public int FeedbackId { get; set; }
    public int OrderId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string FoodName { get; set; } = string.Empty;
    public byte Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class AdminDashboardDto
{
    public DashboardSummaryDto Summary { get; set; } = new();
    public List<DailyOrderTrendDto> DailyOrderTrend { get; set; } = new();
    public List<TopRatedFoodDto> TopRatedFoods { get; set; } = new();
    public List<FeedbackItemDto> RecentFeedbacks { get; set; } = new();
}
