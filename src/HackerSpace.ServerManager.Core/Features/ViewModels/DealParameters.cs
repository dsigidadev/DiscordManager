using HackerSpace.ServerManager.Domain.Entities;

namespace HackerSpace.ServerManager.Core.Features.ViewModels;

public record DealParameters(ulong Sender, ulong Receiver, decimal Amount, string Description)
{
    public Transaction IsAnAddTransaction(string type = "Add")
        => new()
        {
            Amount = Amount,
            Receiver = Receiver,
            Source = Sender,
            Metadata = new()
            {
                Created = DateTimeOffset.UtcNow,
                Description = Description,
                ItsWriteOff = false,
                Type = type
            }
        };
    public Transaction IsWriteOffTransaction(string type = "WriteOff")
        => new()
        {
            Amount = Amount,
            Receiver = Receiver,
            Source = Sender,
            Metadata = new()
            {
                Created = DateTimeOffset.UtcNow,
                Description = Description,
                ItsWriteOff = true,
                Type = type
            }
        };
}


