using HackerSpace.ServerManager.Domain.Entities.Events;
using HackerSpace.ServerManager.Domain.Events;

namespace HackerSpace.ServerManager.Infrastructure.Discord.Interfaces;

public interface IDiscordIntegration
{
    public Task SendNotificationOfRoleUpdateAsync(UserGotNewRoleEvent eventArgs);
    public Task SendNotificationOfLevelUpdateAsync(LevelingUpEvent eventArgs);
    public Task SendNotificationOfTransactionExecutionAsync(TransactionCreatedEvent eventArgs);
}