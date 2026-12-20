using Games.Domain.TreasureHunts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Games.Infrastructure.Persistence.TreasureHunts;

internal static class TreasureHuntConfiguration
{
    public static void ConfigureTreasureHunts(this ModelBuilder modelBuilder)
    {
        ConfigureTreasureHunt(modelBuilder.Entity<TreasureHunt>());
        ConfigureHuntQuiz(modelBuilder.Entity<HuntQuiz>());
        ConfigureHuntLocationChallenge(modelBuilder.Entity<HuntLocationChallenge>());
        ConfigureHuntHiddenPoint(modelBuilder.Entity<HuntHiddenPoint>());
    }

    private static void ConfigureTreasureHunt(EntityTypeBuilder<TreasureHunt> builder)
    {
        builder.Property(hunt => hunt.Status).HasConversion<string>().HasMaxLength(20);

        builder.HasOne(hunt => hunt.Quiz)
            .WithOne()
            .HasForeignKey<HuntQuiz>("TreasureHuntId")
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(hunt => hunt.Quiz).AutoInclude();

        builder.HasMany(hunt => hunt.LocationChallenges)
            .WithOne()
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(hunt => hunt.LocationChallenges).AutoInclude();
    }

    private static void ConfigureHuntQuiz(EntityTypeBuilder<HuntQuiz> builder)
    {
        builder.ToTable("HuntQuizzes");
        builder.Property(quiz => quiz.Id).ValueGeneratedNever();

        builder.OwnsOne(quiz => quiz.Location);
        builder.Navigation(quiz => quiz.Location).IsRequired();

        builder.OwnsMany(quiz => quiz.Questions, questions =>
        {
            questions.ToJson();
            questions.OwnsMany(question => question.Answers);
        });
    }

    private static void ConfigureHuntLocationChallenge(EntityTypeBuilder<HuntLocationChallenge> builder)
    {
        builder.ToTable("HuntLocationChallenges");
        builder.Property(challenge => challenge.Id).ValueGeneratedNever();

        builder.OwnsOne(challenge => challenge.StartLocation);
        builder.Navigation(challenge => challenge.StartLocation).IsRequired();

        builder.HasMany(challenge => challenge.HiddenPoints)
            .WithOne()
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(challenge => challenge.HiddenPoints).AutoInclude();
    }

    private static void ConfigureHuntHiddenPoint(EntityTypeBuilder<HuntHiddenPoint> builder)
    {
        builder.ToTable("HuntHiddenPoints");
        builder.Property(point => point.Id).ValueGeneratedNever();

        builder.OwnsOne(point => point.Location);
        builder.Navigation(point => point.Location).IsRequired();
    }
}
