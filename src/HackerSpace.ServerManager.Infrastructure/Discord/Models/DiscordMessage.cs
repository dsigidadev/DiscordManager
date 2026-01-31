namespace HackerSpace.ServerManager.Infrastructure.Discord.Models;

public class DiscordMessage
{
    public string Content { get; set; }
    public Embed[] Embeds { get; set; }
    public object[] Attachments { get; set; }
}