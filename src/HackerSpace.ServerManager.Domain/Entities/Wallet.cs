using HackerSpace.ServerManager.Domain.Events;

namespace HackerSpace.ServerManager.Domain.Entities;

public class Wallet : Identity, IHasDomainEvent
{
    public Wallet() { }
    public Wallet(ulong id)
    {
        Id = id;
        Balance = 1;
        Transactions = new();
    }
    public decimal Balance { get; set; }
    public List<Transaction>? Transactions { get; set; } = new();
    public List<DomainEvent> DomainEvents { get; set; } = new();

    public void RefillWallet(Transaction transaction)
    {
        if (transaction is null)
            throw new ArgumentNullException(nameof(transaction));

        if (transaction.Amount < 0)
            throw new ArgumentOutOfRangeException(nameof(transaction.Amount));

        Balance += transaction.Amount;
        Transactions?.Add(transaction);
        DomainEvents.Add(new TransactionCreatedEvent()
        {
            Amount = transaction.Amount,
            From = transaction.Source,
            Description = transaction.Metadata.Description,
            ItsWriteOff = false,
            TimeOfEvent = DateTimeOffset.UtcNow,
            WalletId = Id
        });
    }

    public void WriteOffFromWallet(Transaction transaction)
    {
        if (transaction is null)
            throw new ArgumentNullException(nameof(transaction));

        if (transaction.Amount < 0)
            throw new ArgumentOutOfRangeException(nameof(transaction.Amount));

        if (Balance < transaction.Amount)
            throw new ArgumentOutOfRangeException($"{nameof(transaction.Amount)} больше");

        Balance -= transaction.Amount;
        Transactions?.Add(transaction);
        DomainEvents.Add(new TransactionCreatedEvent()
        {
            Amount = transaction.Amount,
            From = transaction.Source,
            ItsWriteOff = true,
            Description = transaction.Metadata.Description,
            TimeOfEvent = DateTimeOffset.UtcNow,
            WalletId = Id
        });
    }
}
