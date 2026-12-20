using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Shared.Jobs.Contracts;
using Shared.Jobs.Core.JobsDemo;
using Shared.Jobs.Infrastructure.Persistence;

namespace Shared.Jobs.Infrastructure;

internal sealed class JobsModuleInitializer : IHostedService
{
    private readonly IServiceProvider _serviceProvider;

    public JobsModuleInitializer(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();

        var dbContext = scope.ServiceProvider.GetRequiredService<JobsDbContext>();
        await dbContext.Database.MigrateAsync();

        var scheduler = scope.ServiceProvider.GetRequiredService<IJobScheduler>();
        scheduler.DefinePeriodicJob(DemoPeriodicJobHandler.DemoKind, DemoPeriodicJobHandler.Interval);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
