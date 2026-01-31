using HackerSpace.ServerManager.Domain.Entities;
using HackerSpace.ServerManager.Domain.Interfaces;

namespace HackerSpace.ServerManager.Core.Features.Wallets.Query;

public sealed record GetWalletSummaryByIdQuery(ulong Id, int TransactionCount) : IRequest<WalletSummary>;

public sealed class GetWalletDetailsByIdQueryHandler
    : BaseFeature<Wallet>, IRequestHandler<GetWalletSummaryByIdQuery, WalletSummary>
{
    private readonly Dictionary<ulong, string> _userNameCache = new();

    private const string DEFAULT_SENDER_NAME = "Hacker Space";

    public GetWalletDetailsByIdQueryHandler
        (IUnitOfWork unitOfWork) : base(unitOfWork) { }

    public async Task<WalletSummary> Handle(GetWalletSummaryByIdQuery request, CancellationToken cancellationToken)
    {
        var wallets = await Repository
            .FindAsync(w => w.Id == request.Id, t => t.Transactions);
        var userWallet = wallets.FirstOrDefault();
        if (userWallet is null)
            throw new NotFoundException("Wallet", request.Id);

        List<TransactionData> transactions = new();
        if (userWallet.Transactions is not null && userWallet.Transactions.Any())
        {
            foreach (var transaction in userWallet.Transactions.TakeLast(request.TransactionCount))
            {
                var details = await ConvertToAsTransactionDetails(transaction);
                transactions.Add(details);
            }
        }
        var walletDetails
            = new WalletSummary(userWallet.Id, userWallet.Balance, transactions);
        return walletDetails;
    }

    private async Task<TransactionData> ConvertToAsTransactionDetails(Transaction transaction)
    {
        string sourceUserName = string.Empty;
        var userRepository = UnitOfWork.GetRepository<User>();
        var exsistInCache = _userNameCache.TryGetValue(transaction.Source, out sourceUserName);
        if (!exsistInCache)
        {
            var user = await userRepository.GetByIdAsync(transaction.Source);
            if (user is not null)
            {
                sourceUserName = user.GlobalName;
                _userNameCache.Add(user.Id, user.GlobalName);
            }
            else
                sourceUserName = DEFAULT_SENDER_NAME;
        }

        return new(transaction.Id, sourceUserName,
            transaction.Amount, transaction.Metadata.ItsWriteOff,
            transaction.Metadata.Type, transaction.Metadata.Description,
            transaction.Metadata.Created);
    }
}

