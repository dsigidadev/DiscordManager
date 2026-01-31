using HackerSpace.ServerManager.Domain.Entities.Events;

namespace HackerSpace.ServerManager.Domain.Entities;

public class User : Identity, IHasDomainEvent
{
    public string? GlobalName { get; set; }
    public string? GuildName { get; set; }
    public string? AvatarUrl { get; set; }
    public ulong StatisticsId { get; set; }
    public Statistics? Statistics { get; set; }
    public ulong WalletId { get; set; }
    public Wallet? Wallet { get; set; }
    public ulong RoleId { get; set; }
    public ServerRole? Role { get; set; }
    public List<DomainEvent> DomainEvents { get; set; } = new();

    public void UpdateRole(ulong newRole)
    {
        if(RoleId ==  newRole) return;
        RoleId = newRole;
        DomainEvents.Add(new UserGotNewRoleEvent(Id, newRole));
    }
}
