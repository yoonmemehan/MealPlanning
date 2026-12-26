namespace SmartCateenManagement.Domain.Auth;
public static class PasswordHelper
{
    public static string HashPassword(string password) => MealPlan.Domain.Security.AccountSecurity.Hash(password);
    public static bool VerifyPassword(string password, string storedHash) => MealPlan.Domain.Security.AccountSecurity.Verify(password, storedHash);
}
