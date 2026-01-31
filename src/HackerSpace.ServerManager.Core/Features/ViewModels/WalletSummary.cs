namespace HackerSpace.ServerManager.Core.Features.ViewModels;

public record WalletSummary(ulong Id, decimal Amount, IReadOnlyCollection<TransactionData> Transactions);
public record TransactionData
    (ulong Id, string Sender,
    decimal Amount, bool ItsWriteOff,
    string Type, string Description,
    DateTimeOffset CreatedDate)
{
    public static TransactionData Empty =>
        new TransactionData(0, "None", 0, false, "None", "N/A", DateTimeOffset.UtcNow);
}
