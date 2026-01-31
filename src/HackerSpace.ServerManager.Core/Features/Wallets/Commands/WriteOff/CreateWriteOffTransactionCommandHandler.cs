using HackerSpace.ServerManager.Core.Features.Wallets.Commands.Base;
using HackerSpace.ServerManager.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace HackerSpace.ServerManager.Core.Features.Wallets.Commands.WriteOff;

public sealed class CreateWriteOffTransactionCommandHandler
    : WalletOperation, IRequestHandler<CreateWriteOffTransactionCommand, DealResult>
{
    public CreateWriteOffTransactionCommandHandler
        (ILogger<WalletOperation> logger, IUnitOfWork unitOfWork) : base(logger, unitOfWork) { }

    public async Task<DealResult> Handle
        (CreateWriteOffTransactionCommand request, CancellationToken cancellationToken)
    {
        var recieverWallet = await GetWalletById(request.Parameters.Receiver);
        if (recieverWallet is null)
            throw new NotFoundException("Wallet", request.Parameters.Receiver);
        try
        {
            await UnitOfWork.BeginTransactionAsync();
            var transaction = request.Parameters.IsWriteOffTransaction();
            recieverWallet.WriteOffFromWallet(transaction);
            Repository.Update(recieverWallet);
            await UnitOfWork.SaveChangesAsync();
            await UnitOfWork.CommitTransactionAsync();
            return DealResult.Success("Transaction successfulyy completed", request.Parameters);
        }
        catch (Exception ex)
        {
            Logger.LogError($"Transaction ended with an error." +
                $" From {request.Parameters.Sender} to {request.Parameters.Receiver}. {ex.Message}");
            await UnitOfWork.RollbackTransaction();
        }
        return DealResult.Fail("Transaction ended with an error", request.Parameters);
    }
}
