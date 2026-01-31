namespace HackerSpace.ServerManager.Domain.Entities;

public class ServerRole : Identity
{
    public ServerRole(ulong id, string name, int level, string? iconUrl)
    {
        Id = id;
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Level = level;
        IconUrl = iconUrl;  
    }
    public string Name { get; set; }
    public int Level { get; set; }
    public string? IconUrl { get; set; }
}
