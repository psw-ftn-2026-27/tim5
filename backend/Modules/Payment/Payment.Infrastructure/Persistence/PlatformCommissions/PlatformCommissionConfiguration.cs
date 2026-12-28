using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.PlatformCommissions;

namespace Payment.Infrastructure.Persistence.PlatformCommissions;

internal static class PlatformCommissionConfiguration
{
    public static void ConfigurePlatformCommissions(this ModelBuilder modelBuilder)
    {
        ConfigurePlatformCommission(modelBuilder.Entity<PlatformCommission>());
    }

    private static void ConfigurePlatformCommission(EntityTypeBuilder<PlatformCommission> builder)
    {
        builder.ComplexProperty(commission => commission.Rate, rate =>
        {
            rate.Property(value => value.Value).HasColumnName("Rate");
        });
    }
}
