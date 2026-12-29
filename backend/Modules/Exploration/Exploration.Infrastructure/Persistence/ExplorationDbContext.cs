using Exploration.Application;
using Exploration.Domain.LocationSearches;
using Exploration.Domain.TourExecutions;
using Exploration.Domain.TouristPositions;
using Exploration.Domain.TourReviews;
using Exploration.Domain.Tours;
using Exploration.Infrastructure.Persistence.LocationSearches;
using Exploration.Infrastructure.Persistence.TourExecutions;
using Exploration.Infrastructure.Persistence.TourReviews;
using Exploration.Infrastructure.Persistence.TouristPositions;
using Exploration.Infrastructure.Persistence.Tours;
using Microsoft.EntityFrameworkCore;
using Shared.Domain.Images;
using Shared.Infrastructure;

namespace Exploration.Infrastructure.Persistence;

internal sealed class ExplorationDbContext : DbContext, IUnitOfWork
{
    public ExplorationDbContext(DbContextOptions<ExplorationDbContext> options) : base(options) { }

    public DbSet<Tour> Tours => Set<Tour>();
    public DbSet<UploadedImage> UploadedImages => Set<UploadedImage>();
    public DbSet<TouristPosition> TouristPositions => Set<TouristPosition>();
    public DbSet<TourExecution> TourExecutions => Set<TourExecution>();
    public DbSet<TourReview> TourReviews => Set<TourReview>();
    public DbSet<LocationSearch> LocationSearches => Set<LocationSearch>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.HasDefaultSchema("exploration");
        builder.ConfigureTours();
        builder.ConfigureUploadedImages();
        builder.ConfigureTouristPositions();
        builder.ConfigureTourExecutions();
        builder.ConfigureTourReviews();
        builder.ConfigureLocationSearches();
    }
}
