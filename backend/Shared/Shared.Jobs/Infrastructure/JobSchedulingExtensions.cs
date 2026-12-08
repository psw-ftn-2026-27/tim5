using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Shared.Infrastructure;
using Shared.Jobs.Contracts;
using Shared.Jobs.Core;
using Shared.Jobs.Core.JobExecution;
using Shared.Jobs.Core.JobScheduling;
using Shared.Jobs.Core.JobsDemo;
using Shared.Jobs.Core.JobsOverview;
using Shared.Jobs.Core.PeriodicJobs;
using Shared.Jobs.Core.ScheduledJobs;
using Shared.Jobs.Infrastructure.Hangfire;
using Shared.Jobs.Infrastructure.Persistence;
using Shared.Jobs.Infrastructure.Persistence.ScheduledJobs;

namespace Shared.Jobs.Infrastructure;

public static class JobSchedulingExtensions
{
    public static IServiceCollection AddJobScheduling(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddModuleDbContext<JobsDbContext>(configuration, "jobs");
        services.AddHostedService<JobsModuleInitializer>();

        // Hangfire keeps its own tables in the hangfire schema and creates them itself. A failing job
        // is retried at most three times, and every failure is logged. Once the retries are used up,
        // JobFailureFilter records the failure on the scheduled job.
        services.AddHangfire((provider, hangfire) => hangfire
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UseFilter(new AutomaticRetryAttribute { Attempts = 3 })
            .UseFilter(new JobFailureFilter(
                provider.GetRequiredService<IServiceScopeFactory>(),
                provider.GetRequiredService<ILogger<JobFailureFilter>>()))
            .UsePostgreSqlStorage(
                options => options.UseNpgsqlConnection(
                    provider.GetRequiredService<IConfiguration>().GetConnectionString("Database")),
                new PostgreSqlStorageOptions { SchemaName = "hangfire" }));

        // Integration tests switch the server off, so no job runs in the background while a test observes the database.
        if (configuration.GetValue("Jobs:RunServer", true))
        {
            services.AddHangfireServer();
        }

        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<JobsDbContext>());
        services.AddScoped<IScheduledJobRepository, ScheduledJobRepository>();
        services.AddScoped<IScheduledJobReadRepository, ScheduledJobReadRepository>();
        services.AddScoped<IPeriodicJobReadRepository, HangfirePeriodicJobReadRepository>();
        services.AddScoped<IJobHistoryReadRepository, HangfireJobHistoryReadRepository>();
        services.AddScoped<IJobQueue, HangfireJobQueue>();

        services.AddScoped<JobSchedulingService>();
        services.AddScoped<IJobScheduler>(provider => provider.GetRequiredService<JobSchedulingService>());
        services.AddScoped<JobExecutionService>();
        services.AddScoped<JobsDemoQueries>();
        services.AddScoped<JobsOverviewQueries>();
        services.AddScoped<JobsOverviewService>();

        services.AddScoped<IJobHandler, DemoJobHandler>();
        services.AddScoped<IPeriodicJobHandler, DemoPeriodicJobHandler>();

        return services;
    }
}
