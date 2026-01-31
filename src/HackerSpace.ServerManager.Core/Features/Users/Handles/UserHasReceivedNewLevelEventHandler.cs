using HackerSpace.ServerManager.Core.Common.Interfaces;
using HackerSpace.ServerManager.Domain.Events;
using Microsoft.Extensions.Caching.Memory;

namespace HackerSpace.ServerManager.Core.Features.Users.Handles;

public class UserHasReceivedNewLevelEventHandler : INotificationHandler<LevelingUpEvent>
{
    private readonly IRoleManager _roleManager;

    public UserHasReceivedNewLevelEventHandler(IRoleManager roleManager)
    {
        _roleManager = roleManager;
    }

    public async Task Handle
        (LevelingUpEvent notification, CancellationToken cancellationToken)
    {
        await Console.Out.WriteLineAsync($"Обработка новой роли для польлзователя {notification.StatisticsId}");
        var suitableRole = _roleManager.GiveSuitableRoleForTheLevel((int)notification.Level);
        await Console.Out.WriteLineAsync(suitableRole.ToString());
        if (suitableRole == 0) return;
        await _roleManager.UpdateUserRoleAsync(notification.StatisticsId, suitableRole);
    }
}
