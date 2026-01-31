namespace HackerSpace.ServerManager.Core.Features.ViewModels;

public record UserDetails
{
    public ulong Id { get; set; }
    public string Role { get; set; }
    public string GuildName { get; set; }
    public string GlobalName { get; set; }
    public StatisticsSummary Statistics { get; set; }
    public WalletSummary Wallet { get; set; }
}
