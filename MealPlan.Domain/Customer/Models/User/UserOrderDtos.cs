using System.ComponentModel.DataAnnotations;

namespace MealPlanning.Models.DTOs.User;

public class CreateOrderRequestDto
{
    [Required]
    public int MenuId { get; set; }

    // SelectionType = "SKIP" ဖြစ်လျှင် FoodId ကို null ထားနိုင်
    public int? FoodId { get; set; }

    [Required]
    public string SelectionType { get; set; } = "MAIN"; // MAIN, SUBSTITUTE, SKIP

    public int Quantity { get; set; } = 1; // Employee = 1 (အလိုအလျောက်), External >= 1
    public bool OverrideWarning { get; set; } = false;
    public string? PaymentMethod { get; set; }
    public bool UsePoints { get; set; } = false;
}

public class UpdateOrderRequestDto
{
    public int? FoodId { get; set; }

    [Required]
    public string SelectionType { get; set; } = "MAIN"; // MAIN, SUBSTITUTE, SKIP

    public int Quantity { get; set; } = 1;
    public bool OverrideWarning { get; set; } = false;
}

public class OrderResponseDto
{
    public int OrderId { get; set; }
    public string OrderCode { get; set; } = string.Empty;
    public string QrToken { get; set; } = string.Empty; // Secure Random Token (Personal Info မပါ)
    public int MenuId { get; set; }
    public DateOnly MenuDate { get; set; }
    public string MealType { get; set; } = string.Empty;
    public DateTime CutoffTime { get; set; }
    public bool CanModify { get; set; } // Cutoff မကျော်သေး + Picked Up/Cancelled မဖြစ်သေး

    public int? FoodId { get; set; }
    public string? FoodName { get; set; }
    public string SelectionType { get; set; } = string.Empty; // MAIN, SUBSTITUTE, SKIP
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }

    public string OrderStatus { get; set; } = string.Empty;   // CONFIRMED, PICKED_UP, CANCELLED, SKIPPED
    public string PaymentStatus { get; set; } = string.Empty; // COMPANY_COVERED, UNPAID, PAID
    public string PaymentMethod { get; set; } = string.Empty; // NONE, CASH, KPAY
    public bool OverrideWarning { get; set; }

    public bool HasFeedback { get; set; }
    public byte? FeedbackRating { get; set; }
    public string? FeedbackComment { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateFeedbackRequestDto
{
    [Required]
    public int OrderId { get; set; }

    [Range(1, 5, ErrorMessage = "Rating သည် 1 မှ 5 အတွင်း ဖြစ်ရပါမည်။")]
    public byte Rating { get; set; }

    [MaxLength(500)]
    public string? Comment { get; set; }
}