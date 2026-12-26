using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
namespace MealPlan.Api;
public sealed class ConflictHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception error, CancellationToken cancellationToken)
    {
        if (error is not DbUpdateConcurrencyException && error is not SqlException { Number: 1205 }
            && error.InnerException is not SqlException { Number: 1205 or 2601 or 2627 }) return false;
        context.Response.StatusCode = StatusCodes.Status409Conflict;
        await context.Response.WriteAsJsonAsync(new { success = false, message = "The record changed or already exists. Refresh and try again." }, cancellationToken);
        return true;
    }
}
