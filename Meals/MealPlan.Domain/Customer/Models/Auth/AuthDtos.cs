using System.ComponentModel.DataAnnotations;

namespace MealPlanning.Models.DTOs.Auth;

public class RegisterRequestDto
{
    [Required(ErrorMessage = "အမည် ထည့်သွင်းပါ။")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "အမည်သည် အနည်းဆုံး ၂ လုံး ရှိရပါမည်။")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email ထည့်သွင်းပါ။")]
    [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]{2,}$",
        ErrorMessage = "Email ပုံစံ မှန်ကန်စွာ ထည့်ပါ (ဥပမာ - name@gmail.com)။")]
    [MaxLength(100)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "ဖုန်းနံပါတ် ထည့်သွင်းပါ။")]
    [RegularExpression(@"^09\d{7,9}$",
        ErrorMessage = "မြန်မာဖုန်းနံပါတ် မှန်ကန်စွာ ထည့်ပါ (ဥပမာ - 09791234567)။")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password ထည့်သွင်းပါ။")]
    [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d).{8,}$",
        ErrorMessage = "Password သည် အနည်းဆုံး ၈ လုံးရှိပြီး အင်္ဂလိပ်စာလုံးနှင့် ဂဏန်း ပါဝင်ရပါမည် (ဥပမာ - Pass1234)။")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Confirm Password ထပ်ရိုက်ထည့်ပါ။")]
    [Compare("Password", ErrorMessage = "Password နှင့် Confirm Password မတူညီပါ။")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

public class LoginRequestDto
{
    [Required(ErrorMessage = "Email ထည့်သွင်းပါ။")]
    [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]{2,}$",
        ErrorMessage = "Email ပုံစံ မှန်ကန်စွာ ထည့်ပါ (ဥပမာ - emp1@company.com)။")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password ထည့်သွင်းပါ။")]
    public string Password { get; set; } = string.Empty;
}

public class AuthResponseDto
{
    public string Token { get; set; } = string.Empty;
    public int UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string? EmployeeId { get; set; }
    public string? Department { get; set; }
}