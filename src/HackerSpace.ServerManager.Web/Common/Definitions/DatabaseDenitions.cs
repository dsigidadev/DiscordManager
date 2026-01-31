using HackerSpace.ServerManager.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace HackerSpace.ServerManager.Web.Common;

public static class DatabaseDenitions
{
    public static void MigrateDatabase(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();

        var context = scope.ServiceProvider.GetRequiredService<PostgreDbContext>();
        context.Database.Migrate();
    }
}
