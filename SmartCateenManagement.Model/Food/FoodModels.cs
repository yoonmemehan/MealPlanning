using System.ComponentModel.DataAnnotations;

namespace SmartCateenManagement.Model.Food;

public class AllergenDto
{
    public int PreferenceId { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class FoodDto
{
    public int FoodId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public string? Ingredients { get; set; }
    public string MeatType { get; set; } = string.Empty;
    public bool IsVegetarian { get; set; }
    public bool IsHalal { get; set; }
    public string SpiceLevel { get; set; } = string.Empty;
    public string OilLevel { get; set; } = string.Empty;
    public string SugarLevel { get; set; } = string.Empty;
    public string SaltLevel { get; set; } = string.Empty;
    public decimal ExternalPrice { get; set; }
    public bool IsSubstituteDefault { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<AllergenDto> Allergens { get; set; } = new();
}

public class CreateFoodRequest
{
    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string Category { get; set; } = string.Empty; // Breakfast / Lunch

    [MaxLength(500)]
    public string? ImageUrl { get; set; }

    public string? Ingredients { get; set; }

    [Required, MaxLength(50)]
    public string MeatType { get; set; } = string.Empty;

    public bool IsVegetarian { get; set; }
    public bool IsHalal { get; set; }

    [Required, MaxLength(30)]
    public string SpiceLevel { get; set; } = "Medium";

    [Required, MaxLength(30)]
    public string OilLevel { get; set; } = "Medium";

    [Required, MaxLength(30)]
    public string SugarLevel { get; set; } = "Medium";

    [Required, MaxLength(30)]
    public string SaltLevel { get; set; } = "Medium";

    [Range(0, 1000000)]
    public decimal ExternalPrice { get; set; }

    public bool IsSubstituteDefault { get; set; }

    public List<int> AllergenPreferenceIds { get; set; } = new();
}

public class UpdateFoodRequest : CreateFoodRequest
{
}

public class ToggleFoodStatusRequest
{
    public bool IsActive { get; set; }
}
