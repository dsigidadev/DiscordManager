using HackerSpace.ServerManager.Web.Common.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using SignalRSwaggerGen.Attributes;

namespace HackerSpace.ServerManager.Web.SignalR.Hubs;

[ApiKeyAuthEndpointFilter]
public class NotificationHub : Hub
{
}
