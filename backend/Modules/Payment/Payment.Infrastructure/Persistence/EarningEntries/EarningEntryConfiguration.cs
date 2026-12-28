using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.EarningEntries;

namespace Payment.Infrastructure.Persistence.EarningEntries;

internal static class EarningEntryConfiguration
{
    public static void ConfigureEarningEntries(this ModelBuilder modelBuilder)
    {
        ConfigureEarningEntry(modelBuilder.Entity<EarningEntry>());
    }

    private static void ConfigureEarningEntry(EntityTypeBuilder<EarningEntry> builder)
    {
        builder.HasIndex(entry => entry.PurchasedAt);
        builder.ComplexProperty(entry => entry.Commission, commission =>
        {
            commission.Property(value => value.Value).HasColumnName("Commission");
        });
    }
}
