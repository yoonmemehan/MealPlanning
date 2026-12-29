using MealPlanning.Models.DTOs.User;
namespace Meals.Web.Models;
public sealed record EditOrderViewModel(OrderResponseDto Order, DailyMenuRecommendationResponseDto Menu);
