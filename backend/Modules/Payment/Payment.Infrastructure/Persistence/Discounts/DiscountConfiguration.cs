using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.Discounts;

namespace Payment.Infrastructure.Persistence.Discounts;

internal static class DiscountConfiguration
{
    public static void ConfigureDiscounts(this ModelBuilder modelBuilder)
    {
        ConfigureDiscount(modelBuilder.Entity<Discount>());
    }

    private static void ConfigureDiscount(EntityTypeBuilder<Discount> builder)
    {
        builder.HasIndex(discount => discount.OwnerId);
        builder.PrimitiveCollection(discount => discount.ProductIds);
        builder.ComplexProperty(discount => discount.Percentage, percentage =>
        {
            percentage.Property(value => value.Value).HasColumnName("Percentage");
        });
        builder.ComplexProperty(discount => discount.Period, period =>
        {
            period.Property(value => value.StartDate).HasColumnName("StartDate");
            period.Property(value => value.EndDate).HasColumnName("EndDate");
        });
    }
}
