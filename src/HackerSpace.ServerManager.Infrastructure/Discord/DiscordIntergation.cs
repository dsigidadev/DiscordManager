// using System.Drawing;
// using HackerSpace.ServerManager.Core.Common.Interfaces;
// using HackerSpace.ServerManager.Domain.Entities.Events;
// using HackerSpace.ServerManager.Domain.Events;
// using HackerSpace.ServerManager.Infrastructure.Discord.Interfaces;
// using HackerSpace.ServerManager.Infrastructure.Discord.Models;
// using Microsoft.Extensions.Logging;
//
// namespace HackerSpace.ServerManager.Infrastructure.Discord;
//
// public class DiscordIntergation : IDiscordIntegration
// {
//     private readonly IDiscordWebhookApi _discordWebhookApi;
//     private readonly IRoleManager _roleManager;
//     private ILogger<DiscordIntergation> _logger;
//
//     public DiscordIntergation(
//         IDiscordWebhookApi webhookApi,
//         IRoleManager roleManager,
//         ILogger<DiscordIntergation> logger)
//     {
//         _roleManager = roleManager;
//         _discordWebhookApi = webhookApi;
//         _logger = logger;
//     }
//
//     public async Task SendNotificationOfRoleUpdateAsync(UserGotNewRoleEvent eventArgs)
//     {
//         var roleName = _roleManager.GetRoleNameById(eventArgs.RoleId);
//         var discordMessage = new DiscordMessage
//         {
//             Content = $"<@{eventArgs.UserId}> поздравляем, теперь ты  `>{roleName}_`",
//             Embeds = null,
//             Attachments = new object[] { }
//         };
//         try
//         {
//             await _discordWebhookApi.SendMessageAsync(discordMessage);
//             _logger.LogInformation($"Сообщение об обновлении роли {eventArgs.RoleId}" +
//                                    $"у пользователя {eventArgs.UserId} успешно отправлено.");
//         }
//         catch (Exception e)
//         {
//             Console.WriteLine(e);
//             _logger.LogError($"Ошибка при отправки сообщения об обновлении роли" +
//                              $"у пользователя {eventArgs.UserId}.");
//         }
//     }
//
//     public async Task SendNotificationOfLevelUpdateAsync(LevelingUpEvent eventArgs)
//     {
//         var discordMessage = new DiscordMessage
//         {
//             Content = $"<@{eventArgs.StatisticsId}>",
//             Embeds = new[]
//             {
//                 new Embed()
//                 {
//                     Color = 16711680,
//                     Description = $"Твой уровень взлома повышен до `{eventArgs.Level}`-го уровня",
//                     Title = $"Подключение прошло успешно",
//                     Thumbnail = new Thumbnail()
//                     {
//                         Url = "https://i.ibb.co/23kvqSx/84vaffws-3.png"
//                     }
//                 }
//             },
//             Attachments = new object[] { }
//         };
//
//         try
//         {
//             await _discordWebhookApi.SendMessageAsync(discordMessage);
//             _logger.LogInformation($"Сообщение о повышении уровня {eventArgs.Level}" +
//                                    $"у пользователя {eventArgs.StatisticsId} успешно отправлено.");
//         }
//         catch (Exception e)
//         {
//             Console.WriteLine(e);
//             _logger.LogInformation($"Ошибка при отправке собщения о повышении уровня {eventArgs.StatisticsId}");
//         }
//     }
//
//     public async Task SendNotificationOfTransactionExecutionAsync(TransactionCreatedEvent eventArgs)
//     {
//         var discordMessage = GetMessageForTransaction(eventArgs);
//         try
//         {
//             await _discordWebhookApi.SendMessageAsync(discordMessage);
//             _logger.LogInformation($"Сообщение о транзакции {eventArgs.WalletId}" +
//                                    $"у пользователя {eventArgs.From} успешно отправлено.");
//         }
//         catch (Exception e)
//         {
//             Console.WriteLine(e);
//             _logger.LogInformation($"Сообщение о транзакции {eventArgs.WalletId}" +
//                                    $"у пользователя {eventArgs.From} завершилось с ошибкой.");
//         }
//     }
//
//     private DiscordMessage GetMessageForTransaction(TransactionCreatedEvent eventArgs)
//     {
//         var status = eventArgs.ItsWriteOff ? ":outbox_tray:" : ":inbox_tray:";
//         var message = eventArgs.ItsWriteOff ? "С вашего счета было списано" : "Баланс пополнен на";
//         var successDiscordMessage = new DiscordMessage
//         {
//             Content = $"<@{eventArgs.WalletId}>",
//             Embeds = new[]
//             {
//                 new Embed()
//                 {
//                     Color = eventArgs.ItsWriteOff ? 16711680 : 65280,
//                     Description = $"Описание \ud83d\udce8 : `{eventArgs.Description}`",
//                     Title = $"{status} {message} {Convert.ToDouble(eventArgs.Amount)} :HSCoin: ."
//                 }
//             },
//             Attachments = new object[] { }
//         };
//
//         var failedMessage = new DiscordMessage
//         {
//             Content = $"<@{eventArgs.WalletId}>",
//             Embeds = new[]
//             {
//                 new Embed()
//                 {
//                     Color = 16711680,
//                     Description = $"Описание \ud83d\udce8 : {eventArgs.Description}",
//                     Title = $"Перевод прошел неудачно",
//                     Footer = new Footer()
//                     {
//                         Text = "Время транзакции:"
//                     },
//                     Timestamp = DateTime.Now.ToLongTimeString()
//                 }
//             },
//             Attachments = new object[] { }
//         };
//
//         return eventArgs.IsPublished ? successDiscordMessage : failedMessage;
//     }
// }