using HackerSpace.ServerManager.Domain.Entities;
using HackerSpace.ServerManager.Domain.Entities.Events;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace HackerSpace.ServerManager.Core.Features.Handlers;

public class RoleAddedEventHandler : INotificationHandler<RoleAddedEvent>
{
    private readonly IMemoryCache _cache;
    private readonly ILogger<RoleAddedEventHandler> _logger;

    public RoleAddedEventHandler(IMemoryCache cache, ILogger<RoleAddedEventHandler> logger)
        => (_cache, _logger) = (cache, logger);

    public async Task Handle(RoleAddedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation($"Update the cache with a new role {notification.RoleId}");
        var rolesInTheCache = _cache.TryGetValue(ServerRoleConstants.RolesKey, out IEnumerable<ServerRole> roles);
        if (!rolesInTheCache)
        {
            _cache.Set(ServerRoleConstants.RolesKey, new ServerRole(notification.RoleId, notification.RoleName, notification.Level, notification.IconUrl));
            return;
        }
        _cache.Remove(ServerRoleConstants.RolesKey);

        var newRoles = roles.ToList();
        newRoles.Add(new ServerRole(notification.RoleId, notification.RoleName, notification.Level, notification.IconUrl));
        _cache.Set(ServerRoleConstants.RolesKey, newRoles);
    }
}
