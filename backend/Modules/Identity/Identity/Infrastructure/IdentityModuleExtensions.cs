using Identity.Contracts;
using Identity.Core;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shared.Infrastructure;
using Shared.Mail.Core.MailDelivery;
using Shared.Mail.Core.MailDemo;

namespace Identity.Infrastructure;

public static class IdentityModuleExtensions
{
    public static IServiceCollection AddIdentityModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddModuleDbContext<IdentityModuleDbContext>(configuration, "identity");
        services.Configure<JwtSettings>(configuration.GetSection("Jwt"));
        services.Configure<AdminSettings>(configuration.GetSection("Admin"));
        services.Configure<DemoContentSettings>(configuration.GetSection("DemoContent"));
        services.AddScoped<JwtTokenFactory>();
        services.AddScoped<IIdentityApi, IdentityApi>();
        services.AddScoped<IUserEmailDirectory, UserEmailDirectory>();
        services.AddScoped<IDemoUserDirectory, DemoUserDirectory>();
        services.AddHostedService<IdentityModuleInitializer>();

        services.AddIdentityCore<ApplicationUser>(options => options.User.RequireUniqueEmail = true)
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<IdentityModuleDbContext>();

        return services;
    }
}
