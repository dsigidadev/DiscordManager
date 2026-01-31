using HackerSpace.ServerManager.Core.Features.Wallets.Commands.Base;
using HackerSpace.ServerManager.Domain.Entities;
using HackerSpace.ServerManager.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace HackerSpace.ServerManager.Core.Features.Wallets.Commands.Transfer;

public sealed class CreateTransferTransactionCommandHandler
    : WalletOperation, IRequestHandler<CreateTransferTransactionCommand, DealResult>
{
    public CreateTransferTransactionCommandHandler
        (ILogger<WalletOperation> logger, IUnitOfWork unitOfWork) : base(logger, unitOfWork) { }

    public async Task<DealResult> Handle
        (CreateTransferTransactionCommand request, CancellationToken cancellationToken)
    {
        try
        {
            await UnitOfWork.BeginTransactionAsync();
            var usersWallets = await GetUsersWallets
                (request.Parameters.Sender, request.Parameters.Receiver);
            if (usersWallets.Sender.Balance < request.Parameters.Amount)
                return DealResult.Fail("Not enough funds", request.Parameters);

            var senderTransaction = request.Parameters.IsWriteOffTransaction("Transfer");
            usersWallets.Sender.WriteOffFromWallet(senderTransaction);

            var recieverTransaction = request.Parameters.IsAnAddTransaction("Transfer");
            usersWallets.Reciever.RefillWallet(recieverTransaction);
            Repository.Update(usersWallets.Sender);
            Repository.Update(usersWallets.Reciever);

            await UnitOfWork.SaveChangesAsync();
            await UnitOfWork.CommitTransactionAsync();
            return DealResult.Success($"The transfer was successful", request.Parameters);
        }
        catch (NotFoundException notFound)
        {
            throw notFound;
        }
        catch (Exception ex)
        {
            Logger.LogError($"Transaction ended with an error." +
                $" From {request.Parameters.Sender} to {request.Parameters.Receiver}. {ex.Message}");
            await UnitOfWork.RollbackTransaction();
        }
        return DealResult.Fail($"The transfer ended with an error", request.Parameters);
    }

    private async Task<(Wallet Sender, Wallet Reciever)> GetUsersWallets
        (ulong sender, ulong reciever)
    {
        var wallets = await Repository
           .FindAsync(w =>
               new List<ulong>() { sender, reciever }
                    .Contains(w.Id));
        var senderWallet = wallets.Where(s => s.Id == sender).FirstOrDefault();
        var receiverWallet = wallets.Where(r => r.Id == reciever).FirstOrDefault();
        if (senderWallet is null | receiverWallet is null)
            throw new NotFoundException($"Wallets", $"{sender} and {reciever}");

        return (Sender: senderWallet, Reciever: receiverWallet);
    }
}
