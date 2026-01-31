using HackerSpace.ServerManager.Domain.Events;
using HackerSpace.ServerManager.Web.SignalR.Hubs;
using MediatR;
using Microsoft.AspNetCore.SignalR;

namespace HackerSpace.ServerManager.Web.SignalR.Handlers.Wallets;

public record NotificationTransaction(ulong WalletId, string Description, decimal Amount, bool ItsWriteOff, DateTimeOffset TimeOfEvent, ulong From);

public class NewTransactionNotificationHandler : INotificationHandler<TransactionCreatedEvent>
{
    private ILogger<NewTransactionNotificationHandler> _logger;
    private IHubContext<NotificationHub> _notificationHubContext;

    public NewTransactionNotificationHandler
        (IHubContext<NotificationHub> notificationHubContext, ILogger<NewTransactionNotificationHandler> logger)
    {
        _notificationHubContext = notificationHubContext;
        _logger = logger;
    }

    public async Task Handle(TransactionCreatedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation
           ($"Wallet {notification.WalletId} " +
           $"get a trnsaction {notification.Description} {notification.DateOccurred}");
        _notificationHubContext
            .Clients.All
            .SendAsync("NotifyAboutTrnsaction",
            new NotificationTransaction(
                notification.WalletId,
                notification.Description,
                notification.Amount,
                notification.ItsWriteOff,
                notification.TimeOfEvent,
                notification.From));
    }
}

