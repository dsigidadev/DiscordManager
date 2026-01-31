using Microsoft.AspNetCore.RateLimiting;

namespace HackerSpace.ServerManager.Web.Common;

public static class RateLimiterDefinition
{
    public static IServiceCollection AddRateLimiterDefinition(this IServiceCollection services)
    {
        services.AddRateLimiter(rateLimiter =>
        {
            rateLimiter.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            rateLimiter.AddFixedWindowLimiter("fixed", options =>
            {
                options.Window = TimeSpan.FromSeconds(40);
                options.PermitLimit = 20;
                options.QueueProcessingOrder = System.Threading.RateLimiting.QueueProcessingOrder.OldestFirst;
            });
        });

        return services;
    }
}
