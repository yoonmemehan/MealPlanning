namespace SmartCateenManagement.Model.Kitchen;

public class FoodCookingItemDto
{
    public int FoodId { get; set; }
    public string FoodName { get; set; } = string.Empty;
    public string DishRole { get; set; } = string.Empty; // Main / Substitute
    public int EmployeeQuantity { get; set; }
    public int ExternalQuantity { get; set; }
    public int TotalQuantity { get; set; }
}

public class MealCookingSummaryDto
{
    public string MealType { get; set; } = string.Empty; // Breakfast / Lunch
    public int EmployeeOrderCount { get; set; }
    public int ExternalOrderCount { get; set; }
    public int TotalMealQuantity { get; set; }
    public List<FoodCookingItemDto> Items { get; set; } = new();
    public List<string> SubstituteDishNotes { get; set; } = new();
}

public class DailyCookingSummaryDto
{
    public DateOnly Date { get; set; }
    public int TotalEmployeeOrders { get; set; }
    public int TotalExternalOrders { get; set; }
    public int TotalMealQuantity { get; set; }
    public List<MealCookingSummaryDto> Meals { get; set; } = new();
}
