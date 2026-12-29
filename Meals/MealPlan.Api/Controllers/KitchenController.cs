using System.Security.Claims;
using System.Text;
using MealPlan.Domain.AppDbContextModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MealPlan.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "KITCHEN,ADMIN")]
public sealed class KitchenController(AppDbContext db) : ControllerBase
{
    public sealed record CheckinRequest(string? QrToken, string? OrderCode, string? PaymentMethod);

    [HttpGet("cooking-summary")]
    public async Task<IActionResult> GetCookingSummary([FromQuery] DateOnly date, [FromQuery] string? mealType = null)
    {
        var ordersQuery = db.TblOrders
            .Include(o => o.Menu)
            .Include(o => o.Food)
            .Include(o => o.User)
            .Where(o => o.Menu.MenuDate == date && o.OrderStatus != "CANCELLED" && o.SelectionType != "SKIP");

        if (!string.IsNullOrWhiteSpace(mealType))
            ordersQuery = ordersQuery.Where(o => o.Menu.MealType == mealType);

        var rows = await ordersQuery
            .GroupBy(o => new { o.Menu.MealType, o.FoodId, FoodName = o.Food!.Name, o.SelectionType })
            .Select(g => new
            {
                g.Key.MealType,
                g.Key.FoodId,
                g.Key.FoodName,
                DishRole = g.Key.SelectionType,
                EmployeeQty = g.Where(x => x.User.Role == "EMPLOYEE").Sum(x => x.Quantity),
                ExternalQty = g.Where(x => x.User.Role == "CUSTOMER").Sum(x => x.Quantity),
                TotalQty = g.Sum(x => x.Quantity),
                SubstituteNote = g.Key.SelectionType == "SUBSTITUTE" ? "Prepare as substitute dish" : ""
            })
            .OrderBy(r => r.MealType).ThenBy(r => r.DishRole).ThenBy(r => r.FoodName)
            .ToListAsync();

        return Ok(rows);
    }

    [HttpGet("cooking-summary/export")]
    public async Task<IActionResult> ExportCookingSummaryCsv([FromQuery] DateOnly date, [FromQuery] string? mealType = null)
    {
        var ordersQuery = db.TblOrders
            .Include(o => o.Menu)
            .Include(o => o.Food)
            .Include(o => o.User)
            .Where(o => o.Menu.MenuDate == date && o.OrderStatus != "CANCELLED" && o.SelectionType != "SKIP");

        if (!string.IsNullOrWhiteSpace(mealType))
            ordersQuery = ordersQuery.Where(o => o.Menu.MealType == mealType);

        var rows = await ordersQuery
            .GroupBy(o => new { o.Menu.MealType, FoodName = o.Food!.Name, o.SelectionType })
            .Select(g => new
            {
                g.Key.MealType,
                g.Key.FoodName,
                DishRole = g.Key.SelectionType,
                EmployeeQty = g.Where(x => x.User.Role == "EMPLOYEE").Sum(x => x.Quantity),
                ExternalQty = g.Where(x => x.User.Role == "CUSTOMER").Sum(x => x.Quantity),
                TotalQty = g.Sum(x => x.Quantity)
            })
            .ToListAsync();

        var sb = new StringBuilder();
        sb.AppendLine("Date,MealType,FoodName,DishRole,EmployeeQty,ExternalQty,TotalQty,SubstituteNote");
        foreach (var r in rows)
        {
            var note = r.DishRole == "SUBSTITUTE" ? "Substitute Dish" : "";
            sb.AppendLine($"{date:yyyy-MM-dd},{r.MealType},\"{r.FoodName}\",{r.DishRole},{r.EmployeeQty},{r.ExternalQty},{r.TotalQty},{note}");
        }

        var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
        return File(bytes, "text/csv", $"CookingSummary_{date:yyyyMMdd}.csv");
    }

    [HttpPost("checkin")]
    public async Task<IActionResult> VerifyAndCheckin([FromBody] CheckinRequest req,
        [FromServices] SmartCateenManagement.Domain.Kitchen.IQrCheckinService checkin)
    {
        var scannerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var result = await checkin.VerifyAndCheckinAsync(scannerId, new SmartCateenManagement.Model.Kitchen.QrVerifyRequest { QrToken = req.QrToken, OrderCode = req.OrderCode });
        if (result.Success && result.Data?.RequiresPayment == true && !string.IsNullOrWhiteSpace(req.PaymentMethod))
            result = await checkin.ConfirmPaymentAndPickupAsync(scannerId, new SmartCateenManagement.Model.Kitchen.ConfirmPaymentPickupRequest { OrderId = result.Data.OrderId, PaymentMethod = req.PaymentMethod });
        return result.Success ? Ok(result) : BadRequest(result);
    }
}
