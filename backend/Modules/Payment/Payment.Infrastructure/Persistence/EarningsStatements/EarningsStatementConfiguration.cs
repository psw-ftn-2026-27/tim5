using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.EarningsStatements;

namespace Payment.Infrastructure.Persistence.EarningsStatements;

internal static class EarningsStatementConfiguration
{
    public static void ConfigureEarningsStatements(this ModelBuilder modelBuilder)
    {
        ConfigureEarningsStatement(modelBuilder.Entity<EarningsStatement>());
    }

    private static void ConfigureEarningsStatement(EntityTypeBuilder<EarningsStatement> builder)
    {
        builder.HasIndex(statement => statement.AuthorId);
        builder.PrimitiveCollection(statement => statement.EntryIds);
        builder.ComplexProperty(statement => statement.Period, period =>
        {
            period.Property(value => value.Year).HasColumnName("Year");
            period.Property(value => value.Month).HasColumnName("Month");
        });
    }
}
