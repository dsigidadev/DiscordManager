using HackerSpace.ServerManager.Core;
using HackerSpace.ServerManager.Domain.Entities;
using HackerSpace.ServerManager.Domain.Events;
using HackerSpace.ServerManager.Domain.Interfaces;
using HackerSpace.ServerManager.Domain.Utils;
using MediatR;
using Microsoft.Extensions.Logging;

namespace HackerSpace.ServerManager.Web.SignalR.Handlers.Wallets;

public class GiveCoinsForLevelingUpEventHandler : INotificationHandler<LevelingUpEvent>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IRepository<Wallet> _walletRepository;
    private readonly ILogger<GiveCoinsForLevelingUpEventHandler> _logger;


    public GiveCoinsForLevelingUpEventHandler
        (IUnitOfWork unitOfWork, ILogger<GiveCoinsForLevelingUpEventHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _walletRepository = _unitOfWork.GetRepository<Wallet>();
        _logger = logger;
    }

    public async Task Handle(LevelingUpEvent notification, CancellationToken cancellationToken)
    {
        var userStatisticsId = notification.StatisticsId;
        var currentUserLevel = notification.Level;
        var noReissue = await CheckTransactionsForReissuance(userStatisticsId, currentUserLevel);
        if (!noReissue)
        {
            _logger.LogInformation($"User {userStatisticsId} has alredy been rewarded for level {currentUserLevel - 1}");
            return;
        }

        var wallet = await _walletRepository.GetByIdAsync(userStatisticsId);
        if (wallet is null)
        {
            _logger.LogCritical($"The user wallet was not initialized when coins were issued");
            throw new NotFoundException("Wallet", userStatisticsId);
        }

        var transaction = CreateLevelUpTransaction(userStatisticsId, currentUserLevel);
        try
        {
            await _unitOfWork.BeginTransactionAsync();
            wallet.RefillWallet(transaction);
            _walletRepository.Update(wallet);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitTransactionAsync();
            _logger.LogInformation($"User {userStatisticsId} was given coins for level {currentUserLevel - 1} upgrade");
            return;

        }
        catch (Exception ex)
        {
            _logger.LogError($"Transaction aborted {ex.Message}");
            await _unitOfWork.RollbackTransaction();
        }
        return;
    }

    private Transaction CreateLevelUpTransaction(ulong userId, uint level)
        => new Transaction()
        {
            Amount = CoinsPerLevelUtils.GetCoinsFromLevel(level),
            Receiver = userId,
            Source = 000100100001010011,
            Metadata = new()
            {
                Created = DateTimeOffset.UtcNow,
                Description = $"Выдача за повышение {level - 1}-го уровня",
                ItsWriteOff = false,
                Type = "Level rewards"
            }
        };

    private async Task<bool> CheckTransactionsForReissuance(ulong walletId, uint level)
    {
        var walletTransactions = (await
            _walletRepository
            .FindAsync(predicate: s => s.Id == walletId,
                       includes: s => s.Transactions)).FirstOrDefault();
        if (walletTransactions is null)
            return false;

        var levelTransactions
            = walletTransactions.Transactions.Where(t => t.Metadata.Type.Equals("Level rewards"));
        var reissuance = levelTransactions.Where(t => t.Metadata.Description.Contains((level - 1).ToString()));
        if (reissuance.Any())
            return false;
        return true;
    }
}
