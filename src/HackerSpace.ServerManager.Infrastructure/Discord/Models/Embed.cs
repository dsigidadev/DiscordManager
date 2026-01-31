namespace HackerSpace.ServerManager.Infrastructure.Discord.Models;

public class Embed
{
    public string Title { get; set; }
    public string Description { get; set; }
    public int? Color { get; set; }
    public Footer? Footer { get; set; }
    public Thumbnail? Thumbnail { get; set; }
    public string? Timestamp { get; set; }
}