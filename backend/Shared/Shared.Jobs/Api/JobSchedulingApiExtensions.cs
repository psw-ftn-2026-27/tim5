using Microsoft.Extensions.DependencyInjection;

namespace Shared.Jobs.Api;

public static class JobSchedulingApiExtensions
{
    public static IMvcBuilder AddJobSchedulingControllers(this IMvcBuilder mvc)
    {
        return mvc.AddApplicationPart(typeof(JobSchedulingApiExtensions).Assembly);
    }
}
