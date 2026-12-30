using Exploration.Domain.LocationSearches;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Exploration.Infrastructure.Persistence.LocationSearches;

internal static class LocationSearchConfiguration
{
    public static void ConfigureLocationSearches(this ModelBuilder modelBuilder)
    {
        ConfigureLocationSearch(modelBuilder.Entity<LocationSearch>());
    }

    private static void ConfigureLocationSearch(EntityTypeBuilder<LocationSearch> builder)
    {
        builder.HasIndex(search => search.ExplorerId);

        builder.OwnsOne(search => search.Area, area =>
        {
            area.OwnsOne(searchArea => searchArea.Center);
            area.Navigation(searchArea => searchArea.Center).IsRequired();
        });
        builder.Navigation(search => search.Area).IsRequired();

        builder.OwnsOne(search => search.PriceRange);

        builder.PrimitiveCollection(search => search.Difficulties)
            .ElementType()
            .HasConversion<string>();
    }
}
