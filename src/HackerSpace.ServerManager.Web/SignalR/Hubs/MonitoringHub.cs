using HackerSpace.ServerManager.Core;
using HackerSpace.ServerManager.Core.Features.Commands;
using HackerSpace.ServerManager.Core.Features.ViewModels;
using HackerSpace.ServerManager.Web.Common.Filters;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using SignalRSwaggerGen.Attributes;

namespace HackerSpace.ServerManager.Web.SignalR.Hubs;

[SignalRHub]
[ApiKeyAuthEndpointFilter]
public class MonitoringHub : Hub
{
    private readonly IMediator _mediator;
    private readonly ILogger<MonitoringHub> _logger;

    public MonitoringHub
        (IMediator mediator, ILogger<MonitoringHub> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    public async Task SendStatisticsAsync(UpdatedStatistics statistics)
    {
        try
        {
            var random = (uint)new Random().Next(5, 15);
            _logger.LogInformation($"Updating the amount of experience a user has {statistics.UserId}");
            await _mediator.Send(new UpdateTheExperienceCommand(statistics.UserId, random));
        }
        catch (NotFoundException notFound)
        {
            _logger.LogError($"User statistics {statistics.UserId} not found, send error response");
            await Clients.All.SendAsync("ErrorResponse", statistics.UserId);
        }
    }
}
