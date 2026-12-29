using System.ComponentModel.DataAnnotations;

namespace SmartCateenManagement.Model.Kitchen;

public class QrVerifyRequest
{
    public string? QrToken { get; set; }
    public string? OrderCode { get; set; }
}

public class ConfirmPaymentPickupRequest
{
    [Required]
    public int OrderId { get; set; }

    [MaxLength(20)]
    public string PaymentMethod { get; set; } = "OnPickup";
}

public class QrCheckinResponse
{
    public int OrderId { get; set; }
    public string OrderCode { get; set; } = string.Empty;
    public string CustomerRole { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string MealType { get; set; } = string.Empty;
    public string FoodName { get; set; } = string.Empty;
    public string? FoodImageUrl { get; set; }
    public int Quantity { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TotalPrice { get; set; }
    public string OrderStatus { get; set; } = string.Empty;
    public string PaymentStatus { get; set; } = string.Empty;
    public string PaymentMethod { get; set; } = string.Empty;
    public bool RequiresPayment { get; set; }
    public int ScannedBy { get; set; }
    public DateTime ScannedAt { get; set; }
}
