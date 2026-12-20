namespace MealPlanning.Models.DTOs.User;

public class PreferenceItemDto
{
    public int PreferenceId { get; set; }
    public string Type { get; set; } = string.Empty; // ALLERGY, DIETARY, WELLNESS
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public byte Priority { get; set; }
    public bool IsSelected { get; set; }
}

public class UpdatePreferencesRequestDto
{
    // Optional ဖြစ်လို့ ဗလာ [] ပို့လည်း ရပါသည်
    public List<int> PreferenceIds { get; set; } = new();
}

public class UserProfileResponseDto
{
    public int UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string Role { get; set; } = string.Empty;
    public string? EmployeeId { get; set; }
    public string? Department { get; set; }
    public string MedicalDisclaimer { get; set; } =
        "သတိပြုရန် - ဤအကြံပြုချက်များသည် အစားအသောက်ရွေးချယ်မှု အကူအညီသာဖြစ်ပြီး ဆေးဘက်ဆိုင်ရာ ဆရာဝန်အကြံပြုချက် အစားထိုးမဟုတ်ပါ။";
    public List<PreferenceItemDto> Preferences { get; set; } = new();
}

public class FoodRecommendationDto
{
    public int FoodId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string DishRole { get; set; } = string.Empty; // MAIN, SUBSTITUTE
    public string? ImageUrl { get; set; }
    public string? Ingredients { get; set; }
    public string MeatType { get; set; } = string.Empty;
    public string SpiceLevel { get; set; } = string.Empty;
    public string OilLevel { get; set; } = string.Empty;
    public string SugarLevel { get; set; } = string.Empty;
    public string SaltLevel { get; set; } = string.Empty;
    public decimal ExternalPrice { get; set; }
    public List<string> Allergens { get; set; } = new();

    // Smart Rule Engine ရလဒ်
    public string RecommendationStatus { get; set; } = "RECOMMENDED"; // DANGER, AVOID, RECOMMENDED
    public List<string> Reasons { get; set; } = new();

    // DANGER သို့ AVOID ဖြစ်လျှင် အစားထိုးအကြံပြုမည့် ဟင်း
    public int? SuggestedSubstituteFoodId { get; set; }
    public string? SuggestedSubstituteFoodName { get; set; }
}

public class DailyMenuRecommendationResponseDto
{
    public int MenuId { get; set; }
    public DateOnly MenuDate { get; set; }
    public string MealType { get; set; } = string.Empty;
    public DateTime CutoffTime { get; set; }
    public bool IsCutoffPassed { get; set; }
    public string UserRole { get; set; } = string.Empty;
    public string MedicalDisclaimer { get; set; } =
        "သတိပြုရန် - ဤအကြံပြုချက်များသည် အစားအသောက်ရွေးချယ်မှု အကူအညီသာဖြစ်ပြီး ဆေးဘက်ဆိုင်ရာ ဆရာဝန်အကြံပြုချက် အစားထိုးမဟုတ်ပါ။";
    public List<FoodRecommendationDto> MainDishes { get; set; } = new();
    public List<FoodRecommendationDto> SubstituteDishes { get; set; } = new();
}