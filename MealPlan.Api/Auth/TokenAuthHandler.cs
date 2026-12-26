using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using MealPlan.Domain.Security;
using Microsoft.IdentityModel.Tokens;
namespace MealPlan.Api.Auth;
public sealed class TokenService(IConfiguration config)
{
    public string CreateToken(int userId, string email, string role, string fullName)
    {
        var key = config["Jwt:Key"] ?? throw new InvalidOperationException("Configure Jwt:Key using user secrets or environment configuration.");
        var claims = new[] {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(ClaimTypes.Email, email),
            new Claim(ClaimTypes.Role, AccountSecurity.NormalizeRole(role)),
            new Claim(ClaimTypes.Name, fullName) };
        var token = new JwtSecurityToken(config["Jwt:Issuer"], config["Jwt:Audience"], claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)), SecurityAlgorithms.HmacSha256));
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
    public static string HashPassword(string password) => AccountSecurity.Hash(password);
}
