using HackerSpace.ServerManager.Domain.Interfaces;
using HackerSpace.ServerManager.Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HackerSpace.ServerManager.Infrastructure;

public static class Dependencies
{
    public static IServiceCollection AddPostgreSql(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(nameof(PostgreDbContext));
        services.AddDbContext<PostgreDbContext>(options =>
        {
            options.UseNpgsql(Environment.GetEnvironmentVariable("ConnectionStrings_DefaultConnection"));
            options.ConfigureWarnings(c => c.Log((RelationalEventId.CommandError, LogLevel.Critical)));
        });
    
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
