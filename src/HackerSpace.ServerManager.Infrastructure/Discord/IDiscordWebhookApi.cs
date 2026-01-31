using HackerSpace.ServerManager.Infrastructure.Discord.Models;
using Refit;

namespace HackerSpace.ServerManager.Infrastructure.Discord;

public interface IDiscordWebhookApi
{
    [Post("")]
    Task SendMessageAsync([Body] DiscordMessage message);
}