using HackerSpace.ServerManager.Domain.Entities.Events;
using HackerSpace.ServerManager.Web.SignalR.Handlers.Statistics;
using HackerSpace.ServerManager.Web.SignalR.Hubs;
using MediatR;
using Microsoft.AspNetCore.SignalR;

namespace HackerSpace.ServerManager.Web.SignalR.Handlers.ServerRole;

public class UpdatingTheRoleNotificationHandler : INotificationHandler<UserGotNewRoleEvent>
{
    private ILogger<LevelUpNotificationHandler> _logger;
    private IHubContext<NotificationHub> _notificationHubContext;

    public UpdatingTheRoleNotificationHandler(
        ILogger<LevelUpNotificationHandler> logger,
        IHubContext<NotificationHub> notificationHubContext)
    {
        _logger = logger;
        _notificationHubContext = notificationHubContext;
    }

    public async Task Handle(UserGotNewRoleEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation($"User {notification.UserId} got a new role {notification.RoleId}");
        await _notificationHubContext
            .Clients.All
            .SendAsync("NotifyAboutRole", notification.UserId, notification.RoleId);
    }
}
