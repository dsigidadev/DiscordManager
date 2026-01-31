using HackerSpace.ServerManager.Core.Features.Query;
using HackerSpace.ServerManager.Infrastructure;
using MediatR;

namespace HackerSpace.ServerManager.Web.Common.Definitions
{
    public static class RoleInitializerDefinitions
    {
        public static void RoleInitialize(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();

            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
            var roles = mediator.Send(new GetAllServerRolesQuery()).Result;
            if (!roles.Any())
                throw new Exception("Role init exception");
        }
    }
}
