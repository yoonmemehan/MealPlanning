using MealPlan.Domain.AppDbContextModels;
using MealPlanning.Models.DTOs.User;
using Microsoft.EntityFrameworkCore;

namespace MealPlanning.Domain.Services;

public class UserOrderService
{
    private readonly AppDbContext _db;

    public UserOrderService(AppDbContext db)
    {
        _db = db;
    }

    // 1. Meal Pre-Order (သို့) Skip Meal တင်ခြင်း
    public async Task<(bool Success, string Message, OrderResponseDto? Order)> CreateOrderAsync(
        int userId, string userRole, CreateOrderRequestDto dto)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
        var menu = await _db.TblDailyMenus
            .FirstOrDefaultAsync(m => m.MenuId == dto.MenuId && m.IsPublished == true);

        if (menu == null)
            return (false, "ဤ Menu ကို မထုတ်ပြန်ရသေးပါ။", null);

        // Cutoff Time စစ်ဆေးခြင်း
        if (MealPlan.Domain.BusinessClock.Now > menu.CutoffTime)
            return (false, "Cutoff Time ကျော်လွန်သွားပြီဖြစ်၍ Order တင်၍မရတော့ပါ။", null);

        var selection = dto.SelectionType.Trim().ToUpperInvariant();
        if (selection is not ("MAIN" or "SUBSTITUTE" or "SKIP"))
            return (false, "Choose MAIN, SUBSTITUTE, or SKIP.", null);
        if (selection != "MAIN" && selection != "SUBSTITUTE" && selection != "SKIP")
            return (false, "SelectionType သည် MAIN, SUBSTITUTE သို့မဟုတ် SKIP ဖြစ်ရပါမည်။", null);

        // External Customer သည် Skip Meal လုပ်စရာမလို
        if (userRole == "CUSTOMER" && selection == "SKIP")
            return (false, "External Customer သည် Skip Meal ရွေးချယ်ရန် မလိုပါ။", null);

        // Employee Duplicate Order Prevention (တစ်နပ်လျှင် ၁ ကြိမ်သာ)
        if (userRole == "EMPLOYEE")
        {
            var alreadyExists = await _db.TblOrders.AnyAsync(o =>
                o.UserId == userId &&
                o.MenuId == dto.MenuId &&
                o.OrderStatus != "CANCELLED");

            if (alreadyExists)
                return (false, "ဤနေ့အတွက် မှာယူပြီးသား (သို့) Skip လုပ်ပြီးသား ဖြစ်ပါသည်။ ပြင်ဆင်လိုပါက Edit လုပ်ပါ။", null);
        }

        // External Customer Daily Order Cap (တစ်ရက် အများဆုံး ၂ ပွဲ)
        if (userRole == "CUSTOMER")
        {
            var reqQty = Math.Max(1, dto.Quantity);
            var dailyOrderedQty = await _db.TblOrders
                .Where(o => o.UserId == userId
                         && o.Menu.MenuDate == menu.MenuDate
                         && o.OrderStatus != "CANCELLED"
                         && o.OrderStatus != "SKIPPED")
                .SumAsync(o => o.Quantity);

            if (dailyOrderedQty + reqQty > 2)
                return (false, "Customer တစ်ဦးလျှင် တစ်ရက် အများဆုံး ၂ ပွဲသာ မှာယူနိုင်ပါသည်။", null);
        }

        TblOrder order;

        if (selection == "SKIP")
        {
            order = new TblOrder
            {
                OrderCode = GenerateOrderCode(),
                QrToken = Guid.NewGuid().ToString("N"),
                UserId = userId,
                MenuId = menu.MenuId,
                FoodId = null,
                SelectionType = "SKIP",
                Quantity = 0,
                UnitPrice = 0,
                TotalPrice = 0,
                OrderStatus = "SKIPPED",
                PaymentStatus = "COMPANY_COVERED",
                PaymentMethod = "NONE",
                OverrideWarning = false,
                CreatedAt = MealPlan.Domain.BusinessClock.Now,
                UpdatedAt = MealPlan.Domain.BusinessClock.Now
            };
        }
        else
        {
            if (dto.FoodId == null)
                return (false, "မှာယူလိုသော ဟင်း (FoodId) ကို ရွေးချယ်ပါ။", null);

            var menuItem = await _db.TblDailyMenuItems
                .FirstOrDefaultAsync(mi => mi.MenuId == menu.MenuId && mi.FoodId == dto.FoodId.Value);

            if (menuItem == null)
                return (false, "ရွေးချယ်သောဟင်းသည် ဤနေ့ Menu ထဲတွင် မပါဝင်ပါ။", null);

            var food = await _db.TblFoods
                .FirstOrDefaultAsync(f => f.FoodId == dto.FoodId.Value && f.IsActive == true);

            if (food == null)
                return (false, "ဤဟင်းကို လက်ရှိ မရရှိနိုင်ပါ။", null);

            // Role အလိုက် Price & Quantity Logic ခွဲခြင်း
            bool isEmployee = userRole == "EMPLOYEE";
            int qty = isEmployee ? 1 : dto.Quantity;
            if (qty < 1)
                return (false, "အရေအတွက် (Quantity) သည် အနည်းဆုံး 1 ဖြစ်ရပါမည်။", null);

            decimal unitPrice = isEmployee ? 0 : food.ExternalPrice;
            decimal totalPrice = unitPrice * qty;
            if (!isEmployee && dto.UsePoints && totalPrice >= 1000)
            {
                var availPts = await GetAvailablePointsAsync(userId);
                if (availPts >= 10)
                    totalPrice -= 1000;
            }
            var reqPayment = dto.PaymentMethod?.Trim().ToUpperInvariant();
            string paymentStatus = isEmployee ? "COMPANY_COVERED" : "UNPAID";
            string paymentMethod = "NONE";

            if (!isEmployee && reqPayment == "WALLET")
            {
                var customer = await _db.TblUsers.FirstOrDefaultAsync(u => u.UserId == userId);
                if (customer == null || customer.WalletBalance < totalPrice)
                {
                    return (false, $"Insufficient wallet balance ({customer?.WalletBalance ?? 0:N0} MMK). Please top up your wallet.", null);
                }
                customer.WalletBalance -= totalPrice;
                paymentStatus = "PAID";
                paymentMethod = "WALLET";
            }
            else if (!isEmployee && reqPayment == "MMQR")
            {
                paymentStatus = "PAID";
                paymentMethod = "MMQR";
            }

            order = new TblOrder
            {
                OrderCode = GenerateOrderCode(),
                QrToken = Guid.NewGuid().ToString("N"), // Secure Random Token
                UserId = userId,
                MenuId = menu.MenuId,
                FoodId = food.FoodId,
                SelectionType = menuItem.DishRole, // MAIN or SUBSTITUTE
                Quantity = qty,
                UnitPrice = unitPrice,
                TotalPrice = totalPrice,
                OrderStatus = "CONFIRMED",
                PaymentStatus = paymentStatus,
                PaymentMethod = paymentMethod,
                OverrideWarning = dto.OverrideWarning,
                CreatedAt = MealPlan.Domain.BusinessClock.Now,
                UpdatedAt = MealPlan.Domain.BusinessClock.Now
            };
        }

        _db.TblOrders.Add(order);
        await _db.SaveChangesAsync();

        await transaction.CommitAsync();
        var response = await BuildOrderDtoAsync(order);
        var msg = selection == "SKIP"
            ? "Skip Meal မှတ်သားပြီးပါပြီ။"
            : "မှာယူခြင်း အောင်မြင်ပါသည်။ QR Code ထုတ်ပေးပြီးပါပြီ။";

        return (true, msg, response);
    }

    // 2. Cutoff Time မတိုင်မီ Order ပြင်ဆင်ခြင်း (Main <-> Substitute <-> Skip)
    public async Task<(bool Success, string Message, OrderResponseDto? Order)> UpdateOrderAsync(
        int userId, string userRole, int orderId, UpdateOrderRequestDto dto)
    {
        var order = await _db.TblOrders
            .FirstOrDefaultAsync(o => o.OrderId == orderId && o.UserId == userId);

        if (order == null)
            return (false, "Order မတွေ့ပါ။", null);

        if (order.OrderStatus == "PICKED_UP" || order.OrderStatus == "CANCELLED")
            return (false, "ထုတ်ယူပြီးသော (သို့) Cancel လုပ်ပြီးသော Order ကို ပြင်ဆင်၍မရပါ။", null);

        var menu = await _db.TblDailyMenus.FirstOrDefaultAsync(m => m.MenuId == order.MenuId);
        if (menu == null || MealPlan.Domain.BusinessClock.Now > menu.CutoffTime)
            return (false, "Cutoff Time ကျော်လွန်သွားပြီဖြစ်၍ ပြင်ဆင်၍မရတော့ပါ။", null);

        var selection = dto.SelectionType.Trim().ToUpperInvariant();
        if (selection is not ("MAIN" or "SUBSTITUTE" or "SKIP"))
            return (false, "Choose MAIN, SUBSTITUTE, or SKIP.", null);
        if (userRole == "CUSTOMER" && selection == "SKIP")
            return (false, "External Customer သည် Skip Meal ပြောင်း၍မရပါ။", null);

        if (selection == "SKIP")
        {
            order.FoodId = null;
            order.SelectionType = "SKIP";
            order.Quantity = 0;
            order.UnitPrice = 0;
            order.TotalPrice = 0;
            order.OrderStatus = "SKIPPED";
            order.OverrideWarning = false;
        }
        else
        {
            if (dto.FoodId == null)
                return (false, "ပြောင်းလဲလိုသော ဟင်း (FoodId) ကို ရွေးချယ်ပါ။", null);

            var menuItem = await _db.TblDailyMenuItems
                .FirstOrDefaultAsync(mi => mi.MenuId == order.MenuId && mi.FoodId == dto.FoodId.Value);

            if (menuItem == null)
                return (false, "ရွေးချယ်သောဟင်းသည် ဤနေ့ Menu ထဲတွင် မပါဝင်ပါ။", null);

            var food = await _db.TblFoods
                .FirstOrDefaultAsync(f => f.FoodId == dto.FoodId.Value && f.IsActive == true);

            if (food == null)
                return (false, "ဤဟင်းကို မရရှိနိုင်ပါ။", null);

            bool isEmployee = userRole == "EMPLOYEE";
            int qty = isEmployee ? 1 : dto.Quantity;
            if (qty < 1)
                return (false, "Quantity သည် အနည်းဆုံး 1 ဖြစ်ရပါမည်။", null);

            order.FoodId = food.FoodId;
            order.SelectionType = menuItem.DishRole;
            order.Quantity = qty;
            order.UnitPrice = isEmployee ? 0 : food.ExternalPrice;
            order.TotalPrice = order.UnitPrice * qty;
            order.OrderStatus = "CONFIRMED";
            order.OverrideWarning = dto.OverrideWarning;
        }

        order.UpdatedAt = MealPlan.Domain.BusinessClock.Now;
        await _db.SaveChangesAsync();

        var response = await BuildOrderDtoAsync(order);
        return (true, "Order ပြင်ဆင်ခြင်း အောင်မြင်ပါသည်။", response);
    }

    // 3. Cutoff Time မတိုင်မီ Order Cancel လုပ်ခြင်း
    public async Task<(bool Success, string Message)> CancelOrderAsync(int userId, int orderId)
    {
        var order = await _db.TblOrders
            .FirstOrDefaultAsync(o => o.OrderId == orderId && o.UserId == userId);

        if (order == null)
            return (false, "Order မတွေ့ပါ။");

        if (order.OrderStatus == "PICKED_UP")
            return (false, "ထုတ်ယူပြီးသော Order ကို Cancel လုပ်၍မရပါ။");

        if (order.OrderStatus == "CANCELLED")
            return (false, "ဤ Order သည် Cancel လုပ်ပြီးသား ဖြစ်ပါသည်။");

        var menu = await _db.TblDailyMenus.FirstOrDefaultAsync(m => m.MenuId == order.MenuId);
        if (menu == null || MealPlan.Domain.BusinessClock.Now > menu.CutoffTime)
            return (false, "Cutoff Time ကျော်လွန်သွားပြီဖြစ်၍ Cancel လုပ်၍မရတော့ပါ။");

        if (order.PaymentStatus == "PAID" && order.PaymentMethod == "WALLET" && order.TotalPrice > 0)
        {
            var customer = await _db.TblUsers.FirstOrDefaultAsync(u => u.UserId == userId);
            if (customer != null)
            {
                customer.WalletBalance += order.TotalPrice;
                order.PaymentStatus = "REFUNDED";
            }
        }

        order.OrderStatus = "CANCELLED";
        order.UpdatedAt = MealPlan.Domain.BusinessClock.Now;
        await _db.SaveChangesAsync();

        return (true, "Order ကို Cancel လုပ်ပြီးပါပြီ။");
    }

    // 4. User ၏ Meal Order History ကြည့်ရှုခြင်း
    public async Task<List<OrderResponseDto>> GetMyOrdersAsync(int userId)
    {
        var orders = await _db.TblOrders
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        var list = new List<OrderResponseDto>();
        foreach (var order in orders)
        {
            list.Add(await BuildOrderDtoAsync(order));
        }
        return list;
    }

    // 5. QR Ticket အသေးစိတ် ကြည့်ရှုခြင်း
    public async Task<OrderResponseDto?> GetOrderQrAsync(int userId, int orderId)
    {
        var order = await _db.TblOrders
            .FirstOrDefaultAsync(o => o.OrderId == orderId && o.UserId == userId);

        if (order == null) return null;
        return await BuildOrderDtoAsync(order);
    }

    // 6. Picked Up ပြီးသော Order အတွက် Star Rating (1-5) & Short Feedback ပေးခြင်း
    public async Task<(bool Success, string Message)> SubmitFeedbackAsync(int userId, CreateFeedbackRequestDto dto)
    {
        var order = await _db.TblOrders
            .FirstOrDefaultAsync(o => o.OrderId == dto.OrderId && o.UserId == userId);

        if (order == null)
            return (false, "Order မတွေ့ပါ။");

        if (order.OrderStatus != "PICKED_UP" || order.FoodId == null)
            return (false, "ထမင်းထုတ်ယူစားသုံးပြီး (Picked Up) မှသာ Rating ပေးနိုင်ပါသည်။");

        var alreadyRated = await _db.TblMealFeedbacks.AnyAsync(f => f.OrderId == order.OrderId);
        if (alreadyRated)
            return (false, "ဤ Order အတွက် Rating ပေးပြီးသား ဖြစ်ပါသည်။");

        var feedback = new TblMealFeedback
        {
            OrderId = order.OrderId,
            UserId = userId,
            FoodId = order.FoodId.Value,
            Rating = dto.Rating,
            Comment = dto.Comment?.Trim(),
            CreatedAt = MealPlan.Domain.BusinessClock.Now
        };

        _db.TblMealFeedbacks.Add(feedback);
        await _db.SaveChangesAsync();

        return (true, "သင့်အကြံပြုချက်နှင့် Rating အတွက် ကျေးဇူးတင်ပါသည်။");
    }

    private async Task<OrderResponseDto> BuildOrderDtoAsync(TblOrder order)
    {
        var menu = await _db.TblDailyMenus.FirstOrDefaultAsync(m => m.MenuId == order.MenuId);
        var food = order.FoodId.HasValue
            ? await _db.TblFoods.FirstOrDefaultAsync(f => f.FoodId == order.FoodId.Value)
            : null;
        var feedback = await _db.TblMealFeedbacks.FirstOrDefaultAsync(f => f.OrderId == order.OrderId);

        bool canModify = menu != null
            && MealPlan.Domain.BusinessClock.Now <= menu.CutoffTime
            && (order.OrderStatus == "CONFIRMED" || order.OrderStatus == "SKIPPED");

        return new OrderResponseDto
        {
            OrderId = order.OrderId,
            OrderCode = order.OrderCode,
            QrToken = order.OrderStatus == "CONFIRMED" || order.OrderStatus == "PICKED_UP"
                ? order.QrToken
                : string.Empty,
            MenuId = order.MenuId,
            MenuDate = menu?.MenuDate ?? DateOnly.FromDateTime(MealPlan.Domain.BusinessClock.Today),
            MealType = menu?.MealType ?? string.Empty,
            CutoffTime = menu?.CutoffTime ?? MealPlan.Domain.BusinessClock.Now,
            CanModify = canModify,
            FoodId = order.FoodId,
            FoodName = food?.Name,
            SelectionType = order.SelectionType,
            Quantity = order.Quantity,
            UnitPrice = order.UnitPrice,
            TotalPrice = order.TotalPrice,
            OrderStatus = order.OrderStatus,
            PaymentStatus = order.PaymentStatus,
            PaymentMethod = order.PaymentMethod,
            OverrideWarning = order.OverrideWarning,
            HasFeedback = feedback != null,
            FeedbackRating = feedback?.Rating,
            FeedbackComment = feedback?.Comment,
            CreatedAt = order.CreatedAt
        };
    }

    public async Task<int> GetAvailablePointsAsync(int userId)
    {
        var orders = await _db.TblOrders
            .AsNoTracking()
            .Where(o => o.UserId == userId && o.OrderStatus != "CANCELLED")
            .Select(o => new { o.PaymentStatus, o.UnitPrice, o.Quantity, o.TotalPrice })
            .ToListAsync();

        var earned = (int)(orders.Where(o => o.PaymentStatus == "PAID" && o.TotalPrice > 0).Sum(o => o.TotalPrice) / 1000m);
        var redeemed = orders.Count(o => o.UnitPrice * o.Quantity > o.TotalPrice) * 10;
        return Math.Max(0, earned - redeemed);
    }

    public async Task<decimal> GetWalletBalanceAsync(int userId)
    {
        var user = await _db.TblUsers.AsNoTracking().FirstOrDefaultAsync(u => u.UserId == userId);
        return user?.WalletBalance ?? 0m;
    }

    public async Task<(bool Success, string Message, decimal NewBalance)> TopUpWalletAsync(int userId, decimal amount, string method)
    {
        if (amount <= 0)
            return (false, "Top-up amount must be greater than 0.", 0m);

        var user = await _db.TblUsers.FirstOrDefaultAsync(u => u.UserId == userId);
        if (user == null)
            return (false, "User not found.", 0m);

        user.WalletBalance += amount;
        await _db.SaveChangesAsync();
        return (true, $"Topped up {amount:N0} MMK via {method}. New balance: {user.WalletBalance:N0} MMK", user.WalletBalance);
    }

    private static string GenerateOrderCode()
    {
        return "ORD-" + Guid.NewGuid().ToString("N")[..16].ToUpperInvariant();
    }
}