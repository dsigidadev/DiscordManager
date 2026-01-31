namespace HackerSpace.ServerManager.Core.Features.ViewModels;

public record StatisticsSummary
{
    public ulong UserId { get; set; }
    public string Username { get; set; }
    public string UserRole { get; set; }
    public string RoleIconUrl { get; set; }
    public uint AnountOfXp { get; set; }
    public uint Level { get; set; } 
    public int MinLimit { get; set; }   
    public int MaxLimit { get; set; }
    public DateTimeOffset RecentExperience { get; set; }
}


