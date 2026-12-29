using Microsoft.EntityFrameworkCore;
namespace MealPlan.Domain.AppDbContextModels;
public partial class AppDbContext
{
    partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
    {
        // Original values participate in UPDATE predicates; no schema change is needed.
        modelBuilder.Entity<TblOrder>().Property(o => o.OrderStatus).IsConcurrencyToken();
        modelBuilder.Entity<TblOrder>().Property(o => o.PaymentStatus).IsConcurrencyToken();
        modelBuilder.Entity<TblOrder>().Property(o => o.UpdatedAt).IsConcurrencyToken();
    }
}
