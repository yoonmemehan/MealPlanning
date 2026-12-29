using Microsoft.EntityFrameworkCore;
using SmartCateenManagement.Database.AppDbContextModels;
using SmartCateenManagement.Model.Auth;
using SmartCateenManagement.Model.Common;
using SmartCateenManagement.Model.Kitchen;

namespace SmartCateenManagement.Domain.Kitchen;

public class QrCheckinService : IQrCheckinService
{
    private readonly AppDbContext _db;

    public QrCheckinService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ApiResponse<QrCheckinResponse>> VerifyAndCheckinAsync(int scannedByUserId, QrVerifyRequest request)
    {
        var token = request.QrToken?.Trim();
        var orderCode = request.OrderCode?.Trim();

        if (string.IsNullOrWhiteSpace(token) && string.IsNullOrWhiteSpace(orderCode))
            return ApiResponse<QrCheckinResponse>.Fail("QR Token or Order Code is required.");

        var order = await _db.TblOrders
            .Include(o => o.User)
            .Include(o => o.Menu)
            .Include(o => o.Food)
            .FirstOrDefaultAsync(o =>
                (!string.IsNullOrWhiteSpace(token) && o.QrToken == token) ||
                (!string.IsNullOrWhiteSpace(orderCode) && o.OrderCode == orderCode));

        var now = DateTime.UtcNow;

        if (order is null)
        {
            await LogScanAsync(null, scannedByUserId, "Invalid", now);
            return ApiResponse<QrCheckinResponse>.Fail("Invalid QR Code or Order Code.");
        }

        if (order.OrderStatus == "Cancelled")
        {
            await LogScanAsync(order.OrderId, scannedByUserId, "Cancelled", now);
            return ApiResponse<QrCheckinResponse>.Fail("Order has been cancelled.");
        }

        if (order.OrderStatus == "PickedUp")
        {
            await LogScanAsync(order.OrderId, scannedByUserId, "Duplicate", now);
            return ApiResponse<QrCheckinResponse>.Fail("Duplicate scan: Order has already been picked up.");
        }

        if (order.User.Role == UserRoles.External && order.PaymentStatus != "Paid")
        {
            await LogScanAsync(order.OrderId, scannedByUserId, "PaymentRequired", now);
            return ApiResponse<QrCheckinResponse>.Ok(
                ToResponse(order, requiresPayment: true, scannedByUserId, now),
                "Payment required (Cash or KPay) before pickup.");
        }

        order.OrderStatus = "PickedUp";
        order.UpdatedAt = now;
        await LogScanAsync(order.OrderId, scannedByUserId, "PickedUp", now);

        return ApiResponse<QrCheckinResponse>.Ok(
            ToResponse(order, requiresPayment: false, scannedByUserId, now),
            "Meal picked up successfully.");
    }

    public async Task<ApiResponse<QrCheckinResponse>> ConfirmPaymentAndPickupAsync(int scannedByUserId, ConfirmPaymentPickupRequest request)
    {
        var method = string.IsNullOrWhiteSpace(request.PaymentMethod) ? "OnPickup" : request.PaymentMethod.Trim();

        var order = await _db.TblOrders
            .Include(o => o.User)
            .Include(o => o.Menu)
            .Include(o => o.Food)
            .FirstOrDefaultAsync(o => o.OrderId == request.OrderId);

        if (order is null)
            return ApiResponse<QrCheckinResponse>.Fail("Order not found.");

        if (order.OrderStatus == "Cancelled")
            return ApiResponse<QrCheckinResponse>.Fail("Cannot pay for a cancelled order.");

        if (order.OrderStatus == "PickedUp")
            return ApiResponse<QrCheckinResponse>.Fail("Order has already been picked up.");

        var now = DateTime.UtcNow;
        order.PaymentStatus = "Paid";
        order.PaymentMethod = method;
        order.OrderStatus = "PickedUp";
        order.UpdatedAt = now;

        await LogScanAsync(order.OrderId, scannedByUserId, "PickedUp", now);

        return ApiResponse<QrCheckinResponse>.Ok(
            ToResponse(order, requiresPayment: false, scannedByUserId, now),
            $"Payment ({method}) received and meal picked up.");
    }

    private async Task LogScanAsync(int? orderId, int scannedBy, string result, DateTime scannedAt)
    {
        _db.TblQrCheckinLogs.Add(new TblQrCheckinLog
        {
            OrderId = orderId,
            ScannedBy = scannedBy,
            ScanResult = result,
            ScannedAt = scannedAt
        });
        await _db.SaveChangesAsync();
    }

    private static QrCheckinResponse ToResponse(TblOrder o, bool requiresPayment, int scannedBy, DateTime scannedAt) => new()
    {
        OrderId = o.OrderId,
        OrderCode = o.OrderCode,
        CustomerRole = o.User.Role,
        CustomerName = o.User.FullName,
        MealType = o.Menu.MealType,
        FoodName = o.Food?.Name ?? "Skipped",
        Quantity = o.Quantity,
        TotalPrice = o.TotalPrice,
        OrderStatus = o.OrderStatus,
        PaymentStatus = o.PaymentStatus,
        PaymentMethod = o.PaymentMethod,
        RequiresPayment = requiresPayment,
        ScannedBy = scannedBy,
        ScannedAt = scannedAt
    };
}
