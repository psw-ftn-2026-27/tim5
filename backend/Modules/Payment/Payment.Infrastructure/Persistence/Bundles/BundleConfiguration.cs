using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.Bundles;

namespace Payment.Infrastructure.Persistence.Bundles;

internal static class BundleConfiguration
{
    public static void ConfigureBundles(this ModelBuilder modelBuilder)
    {
        ConfigureBundle(modelBuilder.Entity<Bundle>());
    }

    private static void ConfigureBundle(EntityTypeBuilder<Bundle> builder)
    {
        builder.HasIndex(bundle => bundle.OwnerId);
        builder.PrimitiveCollection(bundle => bundle.ProductIds);
        builder.ComplexProperty(bundle => bundle.Price, price =>
        {
            price.Property(value => value.Value).HasColumnName("Price");
        });
    }
}
