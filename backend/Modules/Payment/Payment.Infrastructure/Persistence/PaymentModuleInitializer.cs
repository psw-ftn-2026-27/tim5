using Exploration.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Payment.Application.StatementIssuing;
using Payment.Domain.Products;
using Shared.Jobs.Contracts;

namespace Payment.Infrastructure.Persistence;

internal sealed class PaymentModuleInitializer : IHostedService
{
    private static readonly Guid FirstExplorer = Guid.Parse("20000000-0000-0000-0000-000000000001");

    private readonly IServiceProvider _serviceProvider;
    private readonly IHostEnvironment _environment;
    private readonly IConfiguration _configuration;

    public PaymentModuleInitializer(IServiceProvider serviceProvider, IHostEnvironment environment, IConfiguration configuration)
    {
        _serviceProvider = serviceProvider;
        _environment = environment;
        _configuration = configuration;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();

        var dbContext = scope.ServiceProvider.GetRequiredService<PaymentDbContext>();
        await dbContext.Database.MigrateAsync();

        var jobScheduler = scope.ServiceProvider.GetRequiredService<IJobScheduler>();
        jobScheduler.DefinePeriodicJob(StatementIssuingJobHandler.JobKind, StatementIssuingJobHandler.Interval);

        if (SeedsDemoContent())
        {
            await SeedDemoProductsAsync(dbContext);
        }
    }

    // Demo content is written in Development, and on a server only when DemoContent:Enabled
    // is set; either way a product that already exists is left as it is.
    private bool SeedsDemoContent()
    {
        return _environment.IsDevelopment() || bool.TryParse(_configuration["DemoContent:Enabled"], out var enabled) && enabled;
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    // Products for the demo tours seeded by Exploration. A product that already exists is
    // left as it is, so a listing published through the application is never overwritten.
    // The city center walk deliberately gets no product.
    // The names and prices are copied from ExplorationModuleInitializer.CreateDemoTours,
    // which is the source of truth: when a demo tour's name or price changes there, it must
    // be changed here as well.
    private static async Task SeedDemoProductsAsync(PaymentDbContext dbContext)
    {
        var fortress = WellKnownTours.PetrovaradinFortressWalk;
        if (!await dbContext.Products.AnyAsync(p => p.EntityId == fortress))
        {
            dbContext.Products.Add(new Product(fortress, "Šetnja Petrovaradinskom tvrđavom", FirstExplorer, new Price(300), Today()));
        }

        var fruskaGora = WellKnownTours.FruskaGoraBikeRide;
        if (!await dbContext.Products.AnyAsync(p => p.EntityId == fruskaGora))
        {
            dbContext.Products.Add(new Product(fruskaGora, "Biciklom preko Fruške gore", FirstExplorer, new Price(0), Today()));
        }

        await dbContext.SaveChangesAsync();
    }

    private static DateOnly Today() => DateOnly.FromDateTime(DateTime.UtcNow);
}
