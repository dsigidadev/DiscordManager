namespace HackerSpace.ServerManager.Domain.Entities;

public class Transaction : Identity
{
    public ulong Source { get; set; }
    public ulong Receiver { get; set; }
    public decimal Amount { get; set; }
    public Metadata Metadata { get; set; }
    public ulong WalletId { get; set; }
    public Wallet? Wallet { get; set; }
}

public record Metadata
{
    public string Type { get; set; }
    public string Description { get; set; }
    public bool ItsWriteOff { get; set; }
    public DateTimeOffset Created { get; set; }
}
