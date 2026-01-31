using HackerSpace.ServerManager.Domain.Entities;
using HackerSpace.ServerManager.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace HackerSpace.ServerManager.Core.Features.Wallets.Commands.Base;

public abstract class WalletOperation : BaseFeature<Wallet>
{
    protected readonly IRepository<Transaction> TransactionRepository;
    protected readonly ILogger<WalletOperation> Logger;

    protected WalletOperation(ILogger<WalletOperation> logger,IUnitOfWork unitOfWork) : base(unitOfWork)
    {
        Logger = logger;
        TransactionRepository = unitOfWork.GetRepository<Transaction>();
    }

    protected internal async Task<Wallet?> GetWalletById(ulong id)
        => (await Repository
            .FindAsync(
                 w => w.Id == id,
                 t => t.Transactions))
            .FirstOrDefault();
}
