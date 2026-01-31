using HackerSpace.ServerManager.Domain.Entities;
using HackerSpace.ServerManager.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HackerSpace.ServerManager.Core.Features.Query;

public record GetAllBotsQuery() : IRequest<IEnumerable<BotDetails>>;

public sealed class GetAllBotsQueryHanlder : 
    BaseFeature<Bot>, IRequestHandler<GetAllBotsQuery, IEnumerable<BotDetails>>
{
    public GetAllBotsQueryHanlder
        (IUnitOfWork unitOfWork) : base(unitOfWork) { }

    public async Task<IEnumerable<BotDetails>> Handle
        (GetAllBotsQuery request, CancellationToken cancellationToken)
    {
        var bots = await Repository.GetAllAsync();
        if(!bots.Any()) return Enumerable.Empty<BotDetails>();

        var botDetails = bots.Select(
            b => new BotDetails(b.Id, b.ExternalId, b.Name));
        return botDetails;
    }
}
