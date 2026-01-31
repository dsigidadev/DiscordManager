using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.PostgreSql;

namespace HackerSpace.ServerManager.IntegrationTesting.Base;

public class IntegrationTestFactory<TProgram, TDbContext> : WebApplicationFactory<TProgram>, IAsyncLifetime
    where TProgram : class where TDbContext : DbContext
{
    private readonly PostgreSqlContainer _container;

    public TDbContext PostgreContext { get; private set; }
    public IntegrationTestFactory()
    {
        _container = new PostgreSqlBuilder()
            .WithImage("postgres:latest")
            .WithDatabase("db")
            .WithUsername("postgres")
            .WithPassword("postgres")
            .WithPortBinding(5432,5432)
            .WithCleanUp(true)
            .Build();    
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
      
        builder.ConfigureTestServices(services =>
        {
            services.RemoveDbContext<TDbContext>();
            services.AddDbContext<TDbContext>(options => { options.UseNpgsql(_container.GetConnectionString()); });
            PostgreContext = services.EnsureDbCreated<TDbContext>();           
            var descriptorIDataClient = services.FirstOrDefault(descriptor => descriptor.ServiceType == typeof(AuthenticationBuilder));
            services.Remove(descriptorIDataClient);
            
            services.AddAuthentication(defaultScheme: "TestScheme")
                     .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(
                         "TestScheme", options => { });
            services.AddAuthorization(options =>
            {
                options.AddPolicy("ManagersRole",
                     policy => policy.RequireRole("Admin", "Bot", "Manager").AddAuthenticationSchemes("TestScheme"));

                options.AddPolicy("BotsRole",
                     policy => policy.RequireRole("Admin", "Bot").AddAuthenticationSchemes("TestScheme"));

            });
        });
    }

    public async Task InitializeAsync() => await _container.StartAsync();

    public new async Task DisposeAsync() => await _container.DisposeAsync();
}