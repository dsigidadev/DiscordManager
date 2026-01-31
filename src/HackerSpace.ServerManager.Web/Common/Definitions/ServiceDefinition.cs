using HackerSpace.ServerManager.Core;
using HackerSpace.ServerManager.Infrastructure;
using HackerSpace.ServerManager.Web.Common.Filters;
using HackerSpace.ServerManager.Web.Common.Interfaces;
using HackerSpace.ServerManager.Web.Services;
using Microsoft.AspNetCore.HttpOverrides;
using System.Reflection;

namespace HackerSpace.ServerManager.Web.Common;

public static class ServiceDefinition
{
    public static IServiceCollection AddServicesDefinition
        (this IServiceCollection services, IConfiguration configuration)
    {
        services.AddMediatR(config => config.RegisterServicesFromAssemblies(Assembly.GetExecutingAssembly()));
        services.AddTransient<ApiKeyAuthEndpointFilter>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddControllers();
        services.AddSignalR();
        services.AddCore();
        services.AddPostgreSql(configuration);
        services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders =
                ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
        });
        services.AddCors();
        services.AddHttpContextAccessor();
        services.AddMemoryCache();

        return services;
    }
}
