using System.Net;
using System.Text;
using Microsoft.EntityFrameworkCore;
using SmartCateenManagement.Database.AppDbContextModels;
using SmartCateenManagement.Model.Auth;
using SmartCateenManagement.Model.Common;
using SmartCateenManagement.Model.Kitchen;

namespace SmartCateenManagement.Domain.Kitchen;

public class KitchenService : IKitchenService
{
    private readonly AppDbContext _db;

    public KitchenService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ApiResponse<DailyCookingSummaryDto>> GetDailyCookingSummaryAsync(DateOnly date, string? mealType = null)
    {
        var orders = await GetActiveCookingOrdersAsync(date, mealType, null);

        var meals = orders
            .GroupBy(o => o.Menu.MealType)
            .OrderBy(g => g.Key)
            .Select(g =>
            {
                var empOrders = g.Where(o => o.User.Role == UserRoles.Employee).ToList();
                var extOrders = g.Where(o => o.User.Role == UserRoles.External).ToList();

                var items = g
                    .Where(o => o.FoodId.HasValue && o.Food != null)
                    .GroupBy(o => new { FoodId = o.FoodId!.Value, o.Food!.Name, o.SelectionType })
                    .Select(fg => new FoodCookingItemDto
                    {
                        FoodId = fg.Key.FoodId,
                        FoodName = fg.Key.Name,
                        DishRole = fg.Key.SelectionType,
                        EmployeeQuantity = fg.Where(x => x.User.Role == UserRoles.Employee).Sum(x => x.Quantity),
                        ExternalQuantity = fg.Where(x => x.User.Role == UserRoles.External).Sum(x => x.Quantity),
                        TotalQuantity = fg.Sum(x => x.Quantity)
                    })
                    .OrderBy(i => i.DishRole)
                    .ThenBy(i => i.FoodName)
                    .ToList();

                var subNotes = items
                    .Where(i => i.DishRole == "Substitute")
                    .Select(i => $"{i.FoodName}: {i.TotalQuantity} portions (Emp: {i.EmployeeQuantity}, Ext: {i.ExternalQuantity})")
                    .ToList();

                return new MealCookingSummaryDto
                {
                    MealType = g.Key,
                    EmployeeOrderCount = empOrders.Count,
                    ExternalOrderCount = extOrders.Count,
                    TotalMealQuantity = g.Sum(o => o.Quantity),
                    Items = items,
                    SubstituteDishNotes = subNotes
                };
            })
            .ToList();

        var summary = new DailyCookingSummaryDto
        {
            Date = date,
            TotalEmployeeOrders = meals.Sum(m => m.EmployeeOrderCount),
            TotalExternalOrders = meals.Sum(m => m.ExternalOrderCount),
            TotalMealQuantity = meals.Sum(m => m.TotalMealQuantity),
            Meals = meals
        };

        return ApiResponse<DailyCookingSummaryDto>.Ok(summary);
    }

    public async Task<byte[]> ExportDailySummaryCsvAsync(DateOnly date, string? mealType = null, string? customerRole = null)
    {
        var orders = await GetActiveCookingOrdersAsync(date, mealType, customerRole);

        var sb = new StringBuilder();
        sb.AppendLine("Date,MealType,FoodName,DishRole,EmployeeQty,ExternalQty,TotalQty");

        var grouped = orders
            .Where(o => o.FoodId.HasValue && o.Food != null)
            .GroupBy(o => new { o.Menu.MealType, FoodName = o.Food!.Name, o.SelectionType })
            .OrderBy(g => g.Key.MealType)
            .ThenBy(g => g.Key.SelectionType);

        foreach (var g in grouped)
        {
            var empQty = g.Where(x => x.User.Role == UserRoles.Employee).Sum(x => x.Quantity);
            var extQty = g.Where(x => x.User.Role == UserRoles.External).Sum(x => x.Quantity);
            var totalQty = g.Sum(x => x.Quantity);
            sb.AppendLine($"{date:yyyy-MM-dd},{EscapeCsv(g.Key.MealType)},{EscapeCsv(g.Key.FoodName)},{EscapeCsv(g.Key.SelectionType)},{empQty},{extQty},{totalQty}");
        }

        var utf8Bom = Encoding.UTF8.GetPreamble();
        var body = Encoding.UTF8.GetBytes(sb.ToString());
        return utf8Bom.Concat(body).ToArray();
    }

    public async Task<byte[]> ExportDailySummaryExcelAsync(DateOnly date, string? mealType = null, string? customerRole = null)
    {
        var orders = await GetActiveCookingOrdersAsync(date, mealType, customerRole);

        var grouped = orders
            .Where(o => o.FoodId.HasValue && o.Food != null)
            .GroupBy(o => new { o.Menu.MealType, FoodName = o.Food!.Name, o.SelectionType })
            .OrderBy(g => g.Key.MealType)
            .ThenBy(g => g.Key.SelectionType);

        var sb = new StringBuilder();
        sb.AppendLine("<html><head><meta charset='utf-8'/></head><body><table border='1'>");
        sb.AppendLine("<tr><th>Date</th><th>MealType</th><th>FoodName</th><th>DishRole</th><th>EmployeeQty</th><th>ExternalQty</th><th>TotalQty</th></tr>");

        foreach (var g in grouped)
        {
            var empQty = g.Where(x => x.User.Role == UserRoles.Employee).Sum(x => x.Quantity);
            var extQty = g.Where(x => x.User.Role == UserRoles.External).Sum(x => x.Quantity);
            var totalQty = g.Sum(x => x.Quantity);
            sb.AppendLine($"<tr><td>{date:yyyy-MM-dd}</td><td>{WebUtility.HtmlEncode(g.Key.MealType)}</td><td>{WebUtility.HtmlEncode(g.Key.FoodName)}</td><td>{WebUtility.HtmlEncode(g.Key.SelectionType)}</td><td>{empQty}</td><td>{extQty}</td><td>{totalQty}</td></tr>");
        }

        sb.AppendLine("</table></body></html>");
        return Encoding.UTF8.GetBytes(sb.ToString());
    }

    private async Task<List<TblOrder>> GetActiveCookingOrdersAsync(DateOnly date, string? mealType, string? customerRole)
    {
        var query = _db.TblOrders
            .AsNoTracking()
            .Include(o => o.Menu)
            .Include(o => o.Food)
            .Include(o => o.User)
            .Where(o => o.Menu.MenuDate == date
                     && o.OrderStatus != "Cancelled"
                     && o.OrderStatus != "Skipped"
                     && o.SelectionType != "Skipped");

        if (!string.IsNullOrWhiteSpace(mealType))
            query = query.Where(o => o.Menu.MealType == mealType.Trim());

        if (!string.IsNullOrWhiteSpace(customerRole))
            query = query.Where(o => o.User.Role == customerRole.Trim());

        return await query.ToListAsync();
    }

    private static string EscapeCsv(string value) =>
        value.Contains(',') || value.Contains('"')
            ? $"\"{value.Replace("\"", "\"\"")}\""
            : value;
}
