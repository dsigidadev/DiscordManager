using HackerSpace.ServerManager.Domain.Events;
using HackerSpace.ServerManager.Web.SignalR.Hubs;
using MediatR;
using Microsoft.AspNetCore.SignalR;

namespace HackerSpace.ServerManager.Web.SignalR.Handlers.Statistics;

public class LevelUpNotificationHandler : INotificationHandler<LevelingUpEvent>
{
    private ILogger<LevelUpNotificationHandler> _logger;
    private IHubContext<NotificationHub> _notificationHubContext;

    public LevelUpNotificationHandler(
        ILogger<LevelUpNotificationHandler> logger,
        IHubContext<NotificationHub> notificationHubContext)
    {
        _logger = logger;
        _notificationHubContext = notificationHubContext;
    }

    public async Task Handle
        (LevelingUpEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation
            ($"User {notification.StatisticsId} " +
            $"get a new level {notification.Level} {notification.DateOccurred}");
        _notificationHubContext
            .Clients.All
            .SendAsync("NotifyAboutLevel", notification.StatisticsId, notification.Level);
    }
}
