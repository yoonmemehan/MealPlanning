using System.Security.Cryptography;
using System.Text;
using MealPlan.Domain.AppDbContextModels;
using Microsoft.AspNetCore.Identity;

namespace MealPlan.Domain.Security;

public static class AccountSecurity
{
    private static readonly PasswordHasher<TblUser> Hasher = new();
    public static string Hash(string password) => Hasher.HashPassword(new TblUser(), password);
    public static string NormalizeRole(string role) => role.Trim().ToUpperInvariant() switch
    {
        "EXTERNAL" => "CUSTOMER",
        var value => value
    };
    public static bool Verify(string password, string stored)
    {
        if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(stored)) return false;
        try
        {
            if (stored.StartsWith("$2", StringComparison.Ordinal)) return BCrypt.Net.BCrypt.Verify(password, stored);
            if (stored.Contains('.'))
            {
                var parts = stored.Split('.');
                if (parts.Length != 2) return false;
                var salt = Convert.FromBase64String(parts[0]);
                var expected = Convert.FromBase64String(parts[1]);
                if (salt.Length != 16 || expected.Length != 32) return false;
                return CryptographicOperations.FixedTimeEquals(
                    Rfc2898DeriveBytes.Pbkdf2(password, salt, 100_000, HashAlgorithmName.SHA256, 32), expected);
            }
            if (stored.Length == 64 && stored.All(Uri.IsHexDigit))
                return CryptographicOperations.FixedTimeEquals(SHA256.HashData(Encoding.UTF8.GetBytes(password)), Convert.FromHexString(stored));
            return Hasher.VerifyHashedPassword(new TblUser(), stored, password) != PasswordVerificationResult.Failed;
        }
        catch (Exception ex) when (ex is FormatException or ArgumentException or BCrypt.Net.SaltParseException) { return false; }
    }
    public static bool NeedsUpgrade(string stored) => stored.StartsWith("$2", StringComparison.Ordinal)
        || stored.Contains('.') || (stored.Length == 64 && stored.All(Uri.IsHexDigit));
}
