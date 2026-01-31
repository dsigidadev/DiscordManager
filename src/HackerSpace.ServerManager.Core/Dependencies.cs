using FluentValidation;
using HackerSpace.ServerManager.Core.Common;
using HackerSpace.ServerManager.Core.Common.Behaviors;
using HackerSpace.ServerManager.Core.Common.Interfaces;
using HackerSpace.ServerManager.Core.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace HackerSpace.ServerManager.Core;

public static class Dependencies
{
    public static IServiceCollection AddCore(this IServiceCollection services)
    {
        services.AddMediatR(config => config.RegisterServicesFromAssemblies(Assembly.GetExecutingAssembly()));

        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IKeyGenerator, KeyGenerator>();
        services.AddTransient<IRoleManager, RoleManager>();

        services.AddValidatorsFromAssemblies(new[] { Assembly.GetExecutingAssembly() });
        //services.AddTransient(typeof(IPipelineBehavior<,>),
        //        typeof(LoggingBehavior<,>));
        services.AddTransient(typeof(IPipelineBehavior<,>),
                typeof(ValidationBehaviour<,>));

        return services;
    }
}
