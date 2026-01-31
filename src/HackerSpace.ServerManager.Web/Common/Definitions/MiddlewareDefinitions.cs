using HackerSpace.ServerManager.Web.Common.Definitions;
using HackerSpace.ServerManager.Web.Common.Middleware;
using HackerSpace.ServerManager.Web.SignalR.Hubs;
using Microsoft.AspNetCore.HttpOverrides;

namespace HackerSpace.ServerManager.Web.Common;

public static class MiddlewareDefinitions
{
    public static WebApplication Configure(this WebApplication app)
    {
        //if (app.Environment.IsDevelopment())
        //{
        //    app.UseSwagger();
        //    app.UseSwaggerUI();
        //}
        app.UseSwagger();
        app.UseSwaggerUI();
        app.UseRateLimiter();
        app.MigrateDatabase();
        app.RoleInitialize();
        app.UseHttpsRedirection();
        
        app.UseForwardedHeaders(new ForwardedHeadersOptions
        {
            ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
        });
        app.UseHsts();
        app.UseCors();
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseForwardedHeaders();
        
        app.MapControllers();

        app.MapHub<NotificationHub>("/api/notifications");
        app.MapHub<MonitoringHub>("/api/monitoring");
        app.UseMiddleware<CustomExceptionHandlerMiddleware>();
     
        return app;
    }
}
