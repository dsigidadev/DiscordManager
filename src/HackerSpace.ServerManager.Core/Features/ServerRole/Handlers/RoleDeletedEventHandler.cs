using HackerSpace.ServerManager.Domain.Entities;
using HackerSpace.ServerManager.Domain.Entities.Events;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace HackerSpace.ServerManager.Core.Features.Handlers;

internal class RoleDeletedEventHandler : INotificationHandler<RoleDeletedEvent>
{
    private readonly IMemoryCache _cache;
    private readonly ILogger<RoleAddedEventHandler> _logger;

    public RoleDeletedEventHandler(IMemoryCache cache, ILogger<RoleAddedEventHandler> logger)
        => (_cache, _logger) = (cache, logger);

    public async Task Handle(RoleDeletedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation($"Update the cache. Role {notification.RoleId} was delete");
        var rolesInTheCache = _cache.TryGetValue(ServerRoleConstants.RolesKey, out IEnumerable<ServerRole> roles);
        if (!rolesInTheCache) return;
        _cache.Remove(ServerRoleConstants.RolesKey);

        var deletedRoleInCache = roles.Where(r => r.Id == notification.RoleId).SingleOrDefault();
        if (deletedRoleInCache is null) return;
        
        var newRoles = roles.ToList();
        newRoles.RemoveAll(o => o.Id == notification.RoleId);
        _cache.Set(ServerRoleConstants.RolesKey, newRoles);
    }
}

