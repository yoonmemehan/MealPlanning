using System.Security.Claims;
using System.Text;
using MealPlan.Api.Auth;
using MealPlan.Domain.AppDbContextModels;
using MealPlan.Domain.Security;
using MealPlanning.Domain.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SmartCateenManagement.Domain.Admin;
using SmartCateenManagement.Domain.Food;
using SmartCateenManagement.Domain.Kitchen;
using SmartCateenManagement.Domain.Menu;

var builder = WebApplication.CreateBuilder(args);
MealPlan.Domain.BusinessClock.Configure(builder.Configuration["BusinessTimeZone"]);
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
var jwtKey = builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("Configure Jwt:Key in user secrets or environment configuration.");
if (Encoding.UTF8.GetByteCount(jwtKey) < 32) throw new InvalidOperationException("Jwt:Key must contain at least 32 UTF-8 bytes.");
builder.Services.AddSingleton<TokenService>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options => {
    options.TokenValidationParameters = new TokenValidationParameters {
        ValidateIssuer = true, ValidateAudience = true, ValidateLifetime = true, ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"], ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)), ClockSkew = TimeSpan.FromSeconds(30)
    };
    options.Events = new JwtBearerEvents { OnTokenValidated = async context => {
        var id = context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(id, out var userId)) { context.Fail("Invalid account."); return; }
        var db = context.HttpContext.RequestServices.GetRequiredService<AppDbContext>();
        var user = await db.TblUsers.AsNoTracking().FirstOrDefaultAsync(u => u.UserId == userId);
        if (user is null || !user.IsActive || AccountSecurity.NormalizeRole(user.Role) != context.Principal?.FindFirstValue(ClaimTypes.Role))
            context.Fail("Account is inactive or permissions have changed.");
    }};
});
builder.Services.AddAuthorization();
builder.Services.AddScoped<UserProfileService>();
builder.Services.AddScoped<RecommendationService>();
builder.Services.AddScoped<UserOrderService>();
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<IFoodService, FoodService>();
builder.Services.AddScoped<IMenuService, MenuService>();
builder.Services.AddScoped<IKitchenService, KitchenService>();
builder.Services.AddScoped<IQrCheckinService, QrCheckinService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<MealPlan.Api.ConflictHandler>();
var app = builder.Build();
app.UseExceptionHandler();
if (app.Environment.IsDevelopment()) app.MapOpenApi();
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.Run();
public partial class Program { }
